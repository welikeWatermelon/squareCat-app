using SquareCat.Core;
using UnityEngine.UIElements;

namespace SquareCat
{
    /// <summary>만난 곳. 위치를 알면 채워서 보여 주고, 모르면 글로 적게 한다. 비워 둬도 된다.</summary>
    public sealed class PlaceField : VisualElement
    {
        private const int MaxLength = 20;

        private readonly CatRecord _cat;
        private readonly VisualElement _known, _writing;
        private readonly Label _text, _source, _note;
        private readonly TextBox _box;
        private GeoPoint? _point;
        private PlaceSource _from;

        public PlaceField(CatRecord cat)
        {
            _cat = cat;
            _point = cat.Place.Point;
            _from = cat.Place.Source;
            _text = Ui.Text("", "place__text");
            _source = Ui.Text("", "place__source");
            _known = Ui.Box("place").Holding(
                Ui.Icon("pin"),
                Ui.Box("place__middle").Holding(_text, _source),
                Ui.Press(Write, "place__edit").Holding(Ui.Icon("pencil")));
            _box = new TextBox(cat.Place.Label, Texts.PlacePlaceholder, MaxLength).With("text-box--small");
            _note = Ui.Text("", "place__note");
            _writing = Ui.Box().Holding(_box, _note);
            this.Holding(Ui.Text(Texts.PlaceLabel, "field-label"), _known, _writing);
            ShowKnown();
        }

        public CatPlace Place => CatPlace.At(_box.Text, _point, _from);

        public void ShowSearching()
        {
            _known.Show(true);
            _writing.Show(false);
            _text.text = Texts.Join(Texts.PlaceSearching, Texts.ShortDate(_cat.MetDate));
            _source.Show(false);
        }

        /// <param name="point">찾지 못했으면 null.</param>
        public void Fill(GeoPoint? point, PlaceSource from)
        {
            _point = point;
            _from = from;
            ShowKnown();
        }

        private void ShowKnown()
        {
            if (!_point.HasValue)
            {
                Write();
                return;
            }
            string label = _box.Text.Trim();
            _text.text = Texts.Join(
                label.Length > 0 ? label : Texts.PlaceUnnamed, Texts.ShortDate(_cat.MetDate));
            _source.text = _from == PlaceSource.Photo ? Texts.PlaceFromPhoto : Texts.PlaceFromNow;
            _source.Show(true);
            _known.Show(true);
            _writing.Show(false);
        }

        private void Write()
        {
            _note.text = _point.HasValue ? Texts.PlaceUnnamed : Texts.PlaceMissing;
            _known.Show(false);
            _writing.Show(true);
        }
    }
}
