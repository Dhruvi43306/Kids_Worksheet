
"use client";

import React, { useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type SoundItem = {
    Label?: string;
    Text?: string;
    AudioUrl?: string | null;
};

type Payload = {
    QuestionKind?: string;
    Question?: string;
    Words?: string[];
    SoundItems?: SoundItem[];
    Hint?: string;
    Explanation?: string;
};

type DisplaySound = {
    label: string;
    text: string;
    audioUrl: string;
};

function parsePayload(raw: unknown): Payload {
    let value: unknown = raw;

    for (let i = 0; i < 5 && typeof value === "string"; i++) {
        try {
            value = JSON.parse(value);
        } catch (error) {
            console.error("Phoneme question JSON error:", error);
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

function getAudioUrl(sound: string): string {
    const fileName = sound
        .replaceAll("/", "")
        .trim()
        .toLowerCase();

    // Hard C uses the existing K sound recording.
    return `/sounds/phonics/${fileName === "c" ? "k" : fileName}.wav`;
}

const BlendPhonemes: React.FC<QuestionRendererProps> = ({
    question,
    showAnswers,
    onAnswerChange,
}) => {
    const [answer, setAnswer] = useState("");

    const payload = useMemo(
        () => parsePayload(question.questionDataJson),
        [question.questionDataJson]
    );

    const soundItems = useMemo<DisplaySound[]>(() => {
        if (
            Array.isArray(payload.SoundItems) &&
            payload.SoundItems.length > 0
        ) {
            return payload.SoundItems
                .filter((item) => !!item.Text)
                .map((item) => ({
                    label: item.Label ?? item.Text ?? "",
                    text: item.Text ?? "",
                    audioUrl: item.AudioUrl ?? getAudioUrl(item.Text ?? ""),
                }));
        }

        return (payload.Words ?? []).map((sound) => ({
            label: sound,
            text: sound,
            audioUrl: getAudioUrl(sound),
        }));
    }, [payload]);

    const correctAnswer = String(question.correctAnswer ?? "");

    const handleChange = (value: string) => {
        setAnswer(value);
        onAnswerChange(value);
    };

    const playSound = async (url: string) => {
        try {
            const audio = new Audio(url);
            audio.preload = "auto";
            await audio.play();
        } catch (error) {
            console.error("Unable to play phoneme:", url, error);
        }
    };

    const isCorrect =
        answer.trim().toLowerCase() === correctAnswer.trim().toLowerCase();

    return (
        <div className="bph-question">
            {/* <div className="bph-heading">
                <span className="bph-icon">🔊</span>

                <div>
                    <h3>Blend the Sounds</h3>
                    <p>Listen to each sound and blend them into a word.</p>
                </div>
            </div> */}

            <div className="bph-card">
                <div className="bph-label">
                    Question {question.questionNumber}
                </div>

                <h4>{payload.Question || question.questionText}</h4>

                <div className="bph-sound-area">
                    <div className="bph-sound-title">
                        Tap each sound to listen:
                    </div>

                    <div className="bph-sound-list">
                        {soundItems.map((sound, index) => (
                            <React.Fragment key={`${sound.text}-${index}`}>
                                <button
                                    type="button"
                                    className="bph-sound-tile"
                                    onClick={() => playSound(sound.audioUrl)}
                                    aria-label={`Play ${sound.text} sound`}
                                    title={`Play ${sound.text}`}
                                    style={{
                                        cursor: "pointer",
                                        font: "inherit",
                                        border: "0",
                                    }}
                                >
                                    {/* <span>{sound.label}</span> */}
                                    <span aria-hidden="true"> 🔊</span>
                                </button>

                                {index < soundItems.length - 1 && (
                                    <span className="bph-plus">+</span>
                                )}
                            </React.Fragment>
                        ))}
                    </div>

                    {soundItems.length === 0 && (
                        <p className="bph-hint">
                            No phoneme sounds found in the question data.
                        </p>
                    )}

                    <div className="bph-arrow">⬇</div>

                    {/* <div className="bph-blend-caption">
                        Blend the sounds together!
                    </div> */}
                </div>

                <label
                    className="bph-answer-label"
                    htmlFor={`bph-answer-${question.questionNumber}`}
                >
                    Your word
                </label>

                <input
                    id={`bph-answer-${question.questionNumber}`}
                    className="bph-answer-input"
                    type="text"
                    value={answer}
                    onChange={(event) => handleChange(event.target.value)}
                    placeholder="Type the word here..."
                    disabled={showAnswers}
                    autoComplete="off"
                />

                {payload.Hint && !showAnswers && (
                    <div className="bph-hint">
                        💡 {payload.Hint}
                    </div>
                )}

                {showAnswers && (
                    <div
                        className={`bph-feedback ${
                            isCorrect
                                ? "bph-feedback-correct"
                                : "bph-feedback-wrong"
                        }`}
                    >
                        <strong>
                            {isCorrect
                                ? "Great blending! 🎉"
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

export default BlendPhonemes;
