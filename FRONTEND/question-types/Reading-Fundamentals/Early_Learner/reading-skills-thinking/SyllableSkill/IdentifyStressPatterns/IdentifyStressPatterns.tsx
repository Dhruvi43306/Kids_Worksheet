
"use client";

import React, { useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    Question?: string;
    Word?: string;
    Syllables?: string[];
    StressPattern?: string;
    Options?: string[];
    Hint?: string;
    Explanation?: string;
};

function parsePayload(raw: unknown): Payload {
    let value: unknown = raw;

    // Support normal and double-serialized JSON.
    for (let i = 0; i < 5 && typeof value === "string"; i++) {
        try {
            value = JSON.parse(value);
        } catch {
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

const IdentifyStressPatterns: React.FC<QuestionRendererProps> = ({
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

    const options = useMemo(() => {
        const defaults = [
            "First syllable",
            "Second syllable",
            "Third syllable",
            "Fourth syllable",
        ];

        const values = payload.Options?.length
            ? payload.Options
            : defaults;

        return Array.from(
            new Set(
                [...values, correctAnswer].filter(
                    (value) => Boolean(value?.trim())
                )
            )
        );
    }, [payload.Options, correctAnswer]);

    const handleSelect = (value: string) => {
        if (showAnswers) return;

        setSelected(value);
        onAnswerChange(value);
    };

    const isCorrect =
        selected.trim().toLowerCase() ===
        correctAnswer.trim().toLowerCase();

    const stressParts = payload.StressPattern?.split("-") ?? [];

    // Speak a word or syllable using the browser's speech engine.
    const speakText = (text: string) => {
        if (
            typeof window === "undefined" ||
            !("speechSynthesis" in window) ||
            !text.trim()
        ) {
            return;
        }

        window.speechSynthesis.cancel();

        const utterance = new SpeechSynthesisUtterance(
            text.replace(/-/g, " ")
        );

        utterance.lang = "en-US";
        utterance.rate = 0.75;
        utterance.pitch = 1;
        utterance.volume = 1;

        const voices = window.speechSynthesis.getVoices();

        const englishVoice =
            voices.find(
                (voice) =>
                    voice.lang.toLowerCase() === "en-us"
            ) ??
            voices.find(
                (voice) =>
                    voice.lang.toLowerCase().startsWith("en")
            );

        if (englishVoice) {
            utterance.voice = englishVoice;
        }

        utterance.onerror = (event) => {
            console.error(
                `Unable to speak "${text}":`,
                event.error
            );
        };

        window.speechSynthesis.speak(utterance);
    };

    return (
        <div className="isp-question">
            {/* <div className="isp-heading">
                <span className="isp-icon">🎵</span>

                <div>
                    <h3>Identify the Stress Pattern</h3>
                    <p>
                        Find the strongest syllable in the word.
                    </p>
                </div>
            </div> */}

            <div className="isp-card">
                <div className="isp-label">
                    Question {question.questionNumber}
                </div>

                <h4>
                    {payload.Question || question.questionText}
                </h4>

                <div className="isp-word-area">
                   

                    <div className="isp-word-row">
                        <div className="isp-word">
                            {payload.Word || ""}
                        </div>

                        <button
                            type="button"
                            className="isp-audio-button"
                            onClick={() =>
                                speakText(payload.Word ?? "")
                            }
                            disabled={!payload.Word}
                            aria-label={`Listen to ${payload.Word ?? "word"}`}
                            title="Listen to the complete word"
                        >
                            🔊
                        </button>
                    </div>

                    <span className="isp-caption">
                        Listen to each syllable
                    </span>

                    <div className="isp-syllables">
                        {(payload.Syllables ?? []).map(
                            (part, index) => (
                                <div
                                    className="isp-syllable-item"
                                    key={`${part}-${index}`}
                                >
                                    <span className="isp-syllable-text">
                                        {part}
                                    </span>

                                    <button
                                        type="button"
                                        className="isp-syllable-audio"
                                        onClick={() =>
                                            speakText(part)
                                        }
                                        aria-label={`Listen to syllable ${part}`}
                                        title={`Listen to ${part}`}
                                    >
                                        🔊
                                    </button>
                                </div>
                            )
                        )}
                    </div>

                    {/* <p>
                        Listen carefully. Which syllable sounds
                        strongest?
                    </p> */}
                </div>

                <div className="isp-options">
                    {options.map((option, index) => {
                        const active = selected === option;

                        const correct =
                            showAnswers &&
                            option.toLowerCase() ===
                            correctAnswer.toLowerCase();

                        return (
                            <button
                                key={`${option}-${index}`}
                                type="button"
                                className={[
                                    "isp-option",
                                    active ? "isp-selected" : "",
                                    correct ? "isp-correct" : "",
                                    showAnswers &&
                                    active &&
                                    !isCorrect
                                        ? "isp-wrong"
                                        : "",
                                ]
                                    .filter(Boolean)
                                    .join(" ")}
                                onClick={() =>
                                    handleSelect(option)
                                }
                                disabled={showAnswers}
                            >
                                <span className="isp-option-number">
                                    {index + 1}
                                </span>

                                <span>{option}</span>

                                {correct && <b>✓</b>}
                            </button>
                        );
                    })}
                </div>

                {payload.Hint && !showAnswers && (
                    <div className="isp-hint">
                        💡 {payload.Hint}
                    </div>
                )}

                {showAnswers && (
                    <div
                        className={`isp-feedback ${
                            isCorrect
                                ? "isp-good"
                                : "isp-bad"
                        }`}
                    >
                        <strong>
                            {isCorrect
                                ? "You found the strong beat! 🎉"
                                : `Correct answer: ${correctAnswer}`}
                        </strong>

                        {stressParts.length > 0 && (
                            <div className="isp-stress-answer">
                                {stressParts.map((part, index) => {
                                    const stressed =
                                        part !== part.toLowerCase();

                                    return (
                                        <span
                                            key={`${part}-${index}`}
                                            className={
                                                stressed
                                                    ? "isp-stressed"
                                                    : ""
                                            }
                                        >
                                            {part}
                                        </span>
                                    );
                                })}
                            </div>
                        )}

                        {payload.Explanation && (
                            <p>{payload.Explanation}</p>
                        )}

                        <button
                            type="button"
                            className="isp-answer-audio"
                            onClick={() =>
                                speakText(payload.Word ?? "")
                            }
                        >
                            🔊 Listen to the word again
                        </button>
                    </div>
                )}
            </div>
        </div>
    );
};

export default IdentifyStressPatterns;
