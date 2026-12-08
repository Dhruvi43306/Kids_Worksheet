
"use client";

import React, { useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Question?: string;
    Words?: string[];
    Options?: string[];
    Hint?: string;
    Explanation?: string;
};

function parsePayload(raw: unknown): Payload {
    let value: unknown = raw;

    // Supports normal JSON and accidentally double-serialized JSON.
    for (let i = 0; i < 5 && typeof value === "string"; i++) {
        try {
            value = JSON.parse(value);
        } catch (error) {
            console.error("Unable to parse question data:", error);
            return {};
        }
    }

    if (
        value !== null &&
        typeof value === "object" &&
        !Array.isArray(value)
    ) {
        return value as Payload;
    }

    return {};
}

const IdentifySoundDifferences: React.FC<QuestionRendererProps> = ({
    question,
    showAnswers,
    onAnswerChange,
}) => {
    const [selected, setSelected] = useState("");

    const payload = useMemo(
        () => parsePayload(question.questionDataJson),
        [question.questionDataJson]
    );

    const correctAnswer = String(question.correctAnswer ?? "");

    const choices = useMemo(() => {
        const options = payload.Options?.length
            ? payload.Options
            : payload.Words ?? [];

        return Array.from(
            new Set(
                [...options, correctAnswer].filter(Boolean)
            )
        );
    }, [payload.Options, payload.Words, correctAnswer]);

    const handleSelect = (value: string) => {
        if (showAnswers) return;

        setSelected(value);
        onAnswerChange(value);
    };

    // Speak the complete word using the browser's speech engine.
    const playWord = (word: string) => {
        if (
            typeof window === "undefined" ||
            !("speechSynthesis" in window)
        ) {
            console.error(
                "Speech synthesis is not supported by this browser."
            );
            return;
        }

        // Stop the previous word before speaking another.
        window.speechSynthesis.cancel();

        const utterance = new SpeechSynthesisUtterance(word);

        utterance.lang = "en-US";
        utterance.rate = 0.75;
        utterance.pitch = 1;
        utterance.volume = 1;

        const voices = window.speechSynthesis.getVoices();

        const englishVoice = voices.find(
            (voice) =>
                voice.lang.toLowerCase() === "en-us"
        ) ?? voices.find(
            (voice) =>
                voice.lang.toLowerCase().startsWith("en")
        );

        if (englishVoice) {
            utterance.voice = englishVoice;
        }

        utterance.onerror = (event) => {
            console.error(
                "Unable to speak word:",
                word,
                event.error
            );
        };

        window.speechSynthesis.speak(utterance);
    };

    const isCorrect =
        selected.trim().toLowerCase() ===
        correctAnswer.trim().toLowerCase();

    return (
        <div className="isd-question">
            {/* <div className="isd-heading">
                <span className="isd-icon">👂</span>

                <div>
                    <h3>Listen to the sounds!</h3>
                    <p>
                        Listen to each word and choose the word
                        that sounds different.
                    </p>
                </div>
            </div> */}

            <div className="isd-question-card">
                <div className="isd-question-label">
                    Question {question.questionNumber}
                </div>

                <h4>
                    {payload.Question || question.questionText}
                </h4>

                {/* <div className="isd-listen-instruction">
                    <span>🔊</span>
                    Tap the speaker to hear each complete word.
                </div> */}

                <div className="isd-options">
                    {choices.map((word, index) => {
                        const active = selected === word;

                        const correct =
                            showAnswers &&
                            word.toLowerCase() ===
                            correctAnswer.toLowerCase();

                        return (
                            <div
                                key={`${word}-${index}`}
                                className={[
                                    "isd-option-row",
                                    active
                                        ? "isd-option-row-selected"
                                        : "",
                                    correct
                                        ? "isd-option-row-correct"
                                        : "",
                                ]
                                    .filter(Boolean)
                                    .join(" ")}
                            >
                                {/* Play complete word */}
                                <button
                                    type="button"
                                    className="isd-play-button"
                                    onClick={() => playWord(word)}
                                    aria-label={`Listen to ${word}`}
                                    title={`Listen to ${word}`}
                                >
                                    <span aria-hidden="true">
                                        🔊
                                    </span>
                                </button>

                                {/* Select answer */}
                                <button
                                    type="button"
                                    className={[
                                        "isd-option",
                                        active
                                            ? "isd-option-selected"
                                            : "",
                                        correct
                                            ? "isd-option-correct"
                                            : "",
                                        showAnswers &&
                                        active &&
                                        !isCorrect
                                            ? "isd-option-wrong"
                                            : "",
                                    ]
                                        .filter(Boolean)
                                        .join(" ")}
                                    onClick={() =>
                                        handleSelect(word)
                                    }
                                    disabled={showAnswers}
                                >
                                    <span className="isd-option-letter">
                                        {String.fromCharCode(65 + index)}
                                    </span>

                                    <span className="isd-option-word">
                                        {word}
                                    </span>

                                    {correct && (
                                        <span className="isd-check">
                                            ✓
                                        </span>
                                    )}
                                </button>
                            </div>
                        );
                    })}
                </div>

                {payload.Hint && !showAnswers && (
                    <div className="isd-hint">
                        <span>💡</span> {payload.Hint}
                    </div>
                )}

                {showAnswers && (
                    <div
                        className={`isd-feedback ${
                            isCorrect
                                ? "isd-feedback-correct"
                                : "isd-feedback-wrong"
                        }`}
                    >
                        <strong>
                            {isCorrect
                                ? "Excellent! 🎉"
                                : `Correct answer: ${correctAnswer}`}
                        </strong>

                        {payload.Explanation && (
                            <p>{payload.Explanation}</p>
                        )}
                    </div>
                )}
            </div>
        </div>
    );
};

export default IdentifySoundDifferences;
