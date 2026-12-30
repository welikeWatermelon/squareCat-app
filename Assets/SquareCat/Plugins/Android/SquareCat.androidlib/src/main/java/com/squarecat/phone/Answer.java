package com.squarecat.phone;

/** 시간이 걸리는 일의 결과를 C#에 알린다. 짝이 되는 코드는 Runtime/Device/AndroidAnswer.cs이다. */
public interface Answer {
    String OK = "OK";
    String CANCELLED = "CANCELLED";
    String FAILED = "FAILED";
    String NOT_FOUND = "NOT_FOUND";
    String NOT_READY = "NOT_READY";

    /** 어느 스레드에서 불릴지 정해져 있지 않다. */
    void onAnswer(String result);
}
