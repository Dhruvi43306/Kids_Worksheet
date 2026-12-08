
"use client";

import React, { useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type SoundItem = {
    Text?: string;
    text?: string;
    AudioUrl?: string | null;
    audioUrl?: string | null;
};

type DecodePayload = {
    QuestionKind?: string;
    Question?: string;
    Word?: string;
    Sounds?: string[];
    sounds?: string[];
    SoundItems?: SoundItem[];
    soundItems?: SoundItem[];
    Options?: string[];
    options?: string[];
    Hint?: string;
    hint?: string;
    Explanation?: string;
    explanation?: string;
};

type DisplaySound = {
    text: string;
    audioUrl: string;
};

// Handles normal JSON and double-encoded JSON.
function parseDecodePayload(raw: unknown): DecodePayload {
    let value: unknown = raw;

    for (let i = 0; i < 5 && typeof value === "string"; i++) {
        try {
            value = JSON.parse(value);
        } catch (error) {
            console.error("Decode JSON parsing failed:", error);
            return {};
        }
    }

    if (
        value !== null &&
        typeof value === "object" &&
        !Array.isArray(value)
    ) {
        return value as DecodePayload;
    }

    console.error("Invalid decoding question data:", value);
    return {};
}

function getAudioUrl(sound: string): string {
    const fileName = sound
        .replaceAll("/", "")
        .trim()
        .toLowerCase();

    return `/sounds/phonics/${fileName}.wav`;
}

export default function DecodePseudoWords({
    question,
    showAnswers,
    onAnswerChange,
}: QuestionRendererProps) {
    const [selectedAnswer, setSelectedAnswer] = useState("");

    const data = useMemo(
        () => parseDecodePayload(question.questionDataJson),
        [question.questionDataJson]
    );

    const soundItems = useMemo<DisplaySound[]>(() => {
        const suppliedItems = Array.isArray(data.SoundItems)
            ? data.SoundItems
            : Array.isArray(data.soundItems)
                ? data.soundItems
                : [];

        if (suppliedItems.length > 0) {
            return suppliedItems
                .map((item) => {
                    const soundText = item.Text ?? item.text ?? "";

                    if (!soundText.trim()) return null;

                    return {
                        text: soundText,
                        audioUrl:
                            item.AudioUrl ??
                            item.audioUrl ??
                            getAudioUrl(soundText),
                    };
                })
                .filter((item): item is DisplaySound => item !== null);
        }

        const sounds = Array.isArray(data.Sounds)
            ? data.Sounds
            : Array.isArray(data.sounds)
                ? data.sounds
                : [];

        return sounds.map((sound) => ({
            text: sound,
            audioUrl: getAudioUrl(sound),
        }));
    }, [data]);

    const options = Array.isArray(data.Options)
        ? data.Options
        : Array.isArray(data.options)
            ? data.options
            : [];

    const hint = data.Hint ?? data.hint;
    const explanation = data.Explanation ?? data.explanation;

    const playSound = async (url: string) => {
        try {
            const audio = new Audio(url);
            audio.preload = "auto";
            await audio.play();
        } catch (error) {
            console.error(
                "Unable to play phonics sound:",
                url,
                error
            );
        }
    };

    const chooseAnswer = (answer: string) => {
        setSelectedAnswer(answer);
        onAnswerChange(answer);
    };

    return (
        <section className="dpw-question">
            <div className="dpw-heading">
                {/* <span className="dpw-label">
                    ✨ NONSENSE WORD CHALLENGE
                </span> */}

                <h3>{question.questionText}</h3>

                {/* <p>
                    These are made-up words. Use the sounds instead of
                    guessing a familiar word.
                </p> */}
            </div>

            <div className="dpw-sound-panel">
                {/* <div className="dpw-sound-title">
                    <span>Listen to each sound</span>
                    <span>🔊</span>
                </div> */}

                <div className="dpw-sound-list">
                    {soundItems.map((sound, index) => (
                        <button
                            type="button"
                            className="dpw-sound-tile"
                            key={`${sound.text}-${index}`}
                            onClick={() => playSound(sound.audioUrl)}
                            aria-label={`Play sound ${sound.text}`}
                        >
                            <span className="dpw-sound-text">
                                {sound.text}
                            </span>

                            <span className="dpw-sound-icon">
                                🔊
                            </span>
                        </button>
                    ))}
                </div>

                {soundItems.length === 0 && (
                    <p className="dpw-hint">
                        No sounds were provided in this question.
                        Please check the question data.
                    </p>
                )}

                {hint && (
                    <p className="dpw-hint">💡 {hint}</p>
                )}
            </div>

            <div className="dpw-options">
                <h4>Which made-up word do the sounds make?</h4>

                <div className="dpw-option-grid">
                    {options.map((option, index) => {
                        const isSelected =
                            selectedAnswer === option;

                        const isCorrect =
                            showAnswers &&
                            option.toLowerCase() ===
                                (question.correctAnswer ?? "")
                                    .toLowerCase();

                        return (
                            <button
                                type="button"
                                key={`${option}-${index}`}
                                className={[
                                    "dpw-option",
                                    isSelected
                                        ? "dpw-option-selected"
                                        : "",
                                    isCorrect
                                        ? "dpw-option-correct"
                                        : "",
                                ].join(" ")}
                                onClick={() => chooseAnswer(option)}
                            >
                                {option}
                                {isCorrect && <span> ✓</span>}
                            </button>
                        );
                    })}
                </div>
            </div>

            {showAnswers && (
                <div className="dpw-answer">
                    <p>
                        <strong>Correct answer:</strong>{" "}
                        {question.correctAnswer}
                    </p>

                    {explanation && <p>{explanation}</p>}
                </div>
            )}
        </section>
    );
}
