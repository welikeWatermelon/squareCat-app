using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using SquareCat.Core;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace SquareCat
{
    /// <summary>
    /// 네모네모빔 화면. 빔을 쏘고, 기다리는 동안 이름을 받고, 네모냥이를 보여 준다.
    /// 장면의 순서와 움직임은 Core의 BeamShow, 입체는 BeamStudio가 맡고, 여기서는 화면 조각을 옮긴다.
    /// </summary>
    public sealed class BeamView : AppView
    {
        private const float Unit = 100f; // BeamShow의 1은 화면 100pt
        private const float Width = 390f, SmallScreenLift = 50f, LauncherFromBottom = 88f;
        private static readonly Color TileColor = Bridge.ToColor(0x27533C);

        private readonly CatRecord _cat;
        private readonly CatLibrary _library;
        private readonly AdoptionDesk _desk;
        private readonly LocationFinder _locations;
        private readonly Material _surface;
        private readonly Action<AdoptionError> _onBlocked;
        private readonly BeamShow _show;
        private readonly BeamStudio _studio;
        private readonly BeamCurtain _curtain;
        private readonly VisualElement _tile, _photo, _photoPicture;
        private readonly CoatPicture _picture = new CoatPicture().With("beam__picture");
        private readonly VisualElement[] _shards = new VisualElement[BeamShow.ShardCount];
        private readonly bool _isSmall;
        private WaitSheet _sheet;
        private AdoptionError? _error;
        private ScreenFit _fit;

        /// <param name="locations">지금 있는 곳을 만난 곳으로 적을 때만 넣는다. 아니면 null.</param>
        /// <param name="isCalm">'동작 줄이기'가 켜져 있는지.</param>
        /// <param name="onArrive">'공원으로 보내기'를 눌렀을 때.</param>
        /// <param name="onBlocked">변신시키지 못했을 때. 적은 이름은 이미 저장되어 있다.</param>
        public BeamView(
            CatRecord cat, CatLibrary library, AdoptionDesk desk, LocationFinder locations, Material surface,
            ScreenFit fit, bool isCalm, Action onArrive, Action<AdoptionError> onBlocked)
        {
            _cat = cat;
            _library = library;
            _desk = desk;
            _locations = locations;
            _surface = surface;
            _onBlocked = onBlocked;
            _isSmall = fit.IsSmall;

            byte[] sticker = library.LoadImage(cat, CatImage.Sticker);
            _show = new BeamShow(ReadCells(library.LoadImage(cat, CatImage.Cutout)), cat.Id.GetHashCode(), _isSmall, isCalm);
            _studio = new BeamStudio(_show, cat.Body, surface, TileColor);
            _curtain = new BeamCurtain(sticker, desk.IsDemo, onArrive);

            _tile = Ui.Box("beam__tile").Untouchable();
            _photoPicture = new PictureView(sticker, "beam__photo-picture");
            _photo = Ui.Box("beam__photo").Untouchable().Holding(_photoPicture);
            this.With("beam").Holding(_tile, _photo, _picture);
            for (int i = 0; i < _shards.Length; i++) Add(_shards[i] = Ui.Box("shard", "shard--" + i % 4).Untouchable());
            Add(_curtain);
            Adopt();
        }

        public override void Fit(ScreenFit fit)
        {
            _fit = fit;
            _curtain.Fit(fit, _isSmall ? -SmallScreenLift : 0f);
            _sheet?.Fit(fit);
        }

        public override void Tick()
        {
            _show.Tick(Time.deltaTime);
            _studio.Move(Time.deltaTime);
            if (_show.IsAsking) Ask();
            _sheet?.Tick();
            DrawStage();
            _curtain.Draw(_show, _cat);

            // 연출이 끊기지 않게, 기다리는 장면까지 간 다음에 알린다.
            if (_show.Stage == BeamStage.Wait && _error is AdoptionError error) Block(error);
        }

        protected override void OnClose() => _studio.Dispose();

        private async void Adopt()
        {
            try
            {
                await _desk.AdoptAsync(_cat);
                var outfit = await CatDresser.DressAsync(_cat.Traits, _library.LoadImage(_cat, CatImage.Face));
                byte[] faceless = await Task.Run(() => PaintAtlas.Render(outfit.Paint.WithoutFace()));
                if (IsClosed) return;
                _curtain.SetFace(_library.LoadImage(_cat, CatImage.Face));
                _studio.Dress(outfit, faceless);
                _show.IsDrawn = true;
            }
            catch (AdoptionException error)
            {
                _error = error.Error;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Debug.LogException(error);
                _error = AdoptionError.Unknown;
            }
        }

        private void Ask()
        {
            if (_sheet != null) return;
            _sheet = new WaitSheet(_cat, _surface, _studio.SetBody, FinishAsking);
            _sheet.Fit(_fit);
            Add(_sheet);
            FindPlace(_sheet.Form.Place);
        }

        private async void FindPlace(PlaceField field)
        {
            if (_locations == null) return;
            field.ShowSearching();
            var point = await _locations.FindAsync();
            if (!IsClosed) field.Fill(point, PlaceSource.CurrentLocation);
        }

        private void FinishAsking()
        {
            if (_show.IsNamed) return;
            _sheet.Form.SaveTo(_library);
            _sheet.Lower();
            _show.IsNamed = true;
        }

        private void Block(AdoptionError error)
        {
            _error = null;
            if (_sheet != null && !_show.IsNamed) _sheet.Form.SaveTo(_library);
            _sheet?.RemoveFromHierarchy();
            _picture.AddToClassList("beam__picture--blocked");
            _curtain.ShowBlocked();
            _onBlocked(error);
        }

        private void DrawStage()
        {
            var tile = _show.Tile;
            Place(_tile, tile, BeamTile.FullSize, 0f);
            _tile.style.borderTopLeftRadius = _tile.style.borderTopRightRadius =
                _tile.style.borderBottomLeftRadius = _tile.style.borderBottomRightRadius = 64f * tile.Scale;

            Place(_picture, tile, BeamStudio.Width * Unit, 0f);
            _picture.Set(
                _studio.PlainPicture, _studio.PaintedPicture,
                _show.Stage < BeamStage.Coat ? 0f : _show.Stage > BeamStage.Coat ? 1f : _studio.CoatLine);

            // 아래쪽부터 조각으로 바뀌므로 사진은 위쪽만 남긴다.
            float size = BeamShow.CutoutSize * Unit * tile.Scale;
            Place(_photo, tile, BeamShow.CutoutSize * Unit, BeamShow.CutoutLift * Unit);
            _photo.style.height = size * (1f - _show.FlattenLine);
            _photoPicture.style.height = size;
            _photo.Show(_show.FlattenLine < 1f);
            DrawShards(tile);
        }

        private void DrawShards(BeamTile tile)
        {
            float start = _fit.Height - LauncherFromBottom, end = tile.CenterY + BeamTile.FullSize / 2f;
            for (int i = 0; i < _shards.Length; i++)
            {
                var shard = _show.Shard(i);
                var box = _shards[i];
                box.Show(shard.Size > 0f);
                if (!(shard.Size > 0f)) continue;
                bool isGathering = _show.Stage == BeamStage.Charge;
                float spread = isGathering ? 90f : 34f + 60f * shard.Position.Y;
                float y = isGathering ? start - shard.Position.Y * 90f : Mathf.Lerp(start, end, shard.Position.Y);
                float size = 24f * shard.Size;
                box.style.left = Width / 2f + shard.Position.X * spread - size / 2f;
                box.style.top = y - size / 2f;
                box.style.width = box.style.height = size;
                box.style.rotate = new Rotate(shard.Turn);
            }
        }

        /// <param name="lift">받침 가운데에서 올라간 높이.</param>
        private static void Place(VisualElement element, BeamTile tile, float fullSize, float lift)
        {
            float size = fullSize * tile.Scale;
            element.style.left = (Width - size) / 2f;
            element.style.top = tile.CenterY - lift * tile.Scale - size / 2f;
            element.style.width = size;
            element.style.height = size;
        }

        private static List<BeamCell> ReadCells(byte[] cutoutFile)
        {
            var texture = Pictures.Open(cutoutFile);
            var picture = Pictures.Read(texture);
            Object.Destroy(texture);
            var alpha = new PixelGrid<byte>(
                Array.ConvertAll(picture.Pixels, color => color.a), picture.Width, picture.Height);
            return BeamCells.Find(alpha, (x, y) =>
            {
                var color = picture[x, y];
                return new Rgb(color.r << 16 | color.g << 8 | color.b);
            });
        }
    }
}
