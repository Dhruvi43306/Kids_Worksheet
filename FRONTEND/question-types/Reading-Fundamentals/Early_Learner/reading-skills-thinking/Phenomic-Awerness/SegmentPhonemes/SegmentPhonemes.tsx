
"use client";

import React, { useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Question?: string;
    Words?: string[];
    SoundItems?: {
        Label?: string;
        Text?: string;
        AudioUrl?: string | null;
    }[];
    Hint?: string;
    Explanation?: string;
};

type DisplaySound = {
    text: string;
    audioUrl: string;
};

function parsePayload(raw: unknown): Payload {
    let value: unknown = raw;

    for (let i = 0; i < 5 && typeof value === "string"; i++) {
        try {
            value = JSON.parse(value);
        } catch (error) {
            console.error("Segment phonemes JSON parsing failed:", error);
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

// Convert phoneme notation into an audio URL.
// /c/ uses k.wav because the existing audio folder has k.wav.
function getAudioUrl(sound: string): string {
    const fileName = sound
        .replaceAll("/", "")
        .trim()
        .toLowerCase();

    const audioFile = fileName === "c" ? "k" : fileName;

    return `/sounds/phonics/${audioFile}.wav`;
}

// Supports /c/ /a/ /t/ and c a t.
function getPhonemes(value: string): string[] {
    const matches = value.match(/\/[^/]+\/|[^\s]+/g) ?? [];

    return matches.map((item) => item.trim()).filter(Boolean);
}

const SegmentPhonemes: React.FC<QuestionRendererProps> = ({
    question,
    showAnswers,
    onAnswerChange,
}) => {
    const [answer, setAnswer] = useState("");

    const payload = useMemo(
        () => parsePayload(question.questionDataJson),
        [question.questionDataJson]
    );

    const word = payload.Words?.[0] ?? "";

    const correctAnswer = String(question.correctAnswer ?? "");

    // Before checking: show sounds entered by the learner.
    // After checking: show the correct phoneme sequence.
    const displayedPhonemes = useMemo(() => {
        const source = showAnswers ? correctAnswer : answer;
        return getPhonemes(source);
    }, [answer, correctAnswer, showAnswers]);

    const soundItems = useMemo<DisplaySound[]>(() => {
        if (
            showAnswers &&
            Array.isArray(payload.SoundItems) &&
            payload.SoundItems.length > 0
        ) {
            return payload.SoundItems
                .filter((item) => !!item.Text)
                .map((item) => ({
                    text: item.Text ?? "",
                    audioUrl:
                        item.AudioUrl ??
                        getAudioUrl(item.Text ?? ""),
                }));
        }

        return displayedPhonemes.map((sound) => ({
            text: sound,
            audioUrl: getAudioUrl(sound),
        }));
    }, [displayedPhonemes, payload.SoundItems, showAnswers]);

    const handleChange = (value: string) => {
        setAnswer(value);
        onAnswerChange(value);
    };

    const normalize = (value: string) =>
        value
            .toLowerCase()
            .replace(/[\/\s]+/g, "")
            .trim();

    const isCorrect =
        normalize(answer) === normalize(correctAnswer);

    const playSound = async (url: string) => {
        try {
            const audio = new Audio(url);
            audio.preload = "auto";
            await audio.play();
        } catch (error) {
            console.error(
                "Unable to play phoneme audio:",
                url,
                error
            );
        }
    };

    return (
        <div className="sph-question">
            {/* <div className="sph-heading">
                <span className="sph-icon">🧩</span>

                <div>
                    <h3>Break the Word into Sounds</h3>
                    <p>
                        Say the word slowly and identify each sound.
                    </p>
                </div>
            </div> */}

            <div className="sph-card">
                <div className="sph-label">
                    Question {question.questionNumber}
                </div>

                <h4>
                    {payload.Question || question.questionText}
                </h4>

                <div className="sph-word-area">
                    {/* <span className="sph-word-caption">
                        Your word
                    </span> */}

                    <div className="sph-word">
                        {word}
                    </div>

                    {/* <p>
                        How many different sounds can you hear?
                    </p> */}
                </div>

                <label
                    className="sph-answer-label"
                    htmlFor={`sph-answer-${question.questionNumber}`}
                >
                    Write the sounds in order
                </label>

                <input
                    id={`sph-answer-${question.questionNumber}`}
                    className="sph-answer-input"
                    type="text"
                    value={answer}
                    onChange={(event) =>
                        handleChange(event.target.value)
                    }
                    placeholder="Example: /c/ /a/ /t/"
                    disabled={showAnswers}
                    autoComplete="off"
                />

                {/* <div className="sph-example">
                    <span>✏️</span>
                    Separate each sound with a space.
                </div> */}

                {/* Clickable phoneme audio buttons */}
                {soundItems.length > 0 && (
                    <div className="sph-audio-area">
                        <h4>
                            {showAnswers
                                ? "Listen to the correct sounds"
                                : "Listen to your sounds"}
                        </h4>

                        <p>
                            Tap each sound to hear its phoneme.
                        </p>

                        <div className="sph-audio-list">
                            {soundItems.map((sound, index) => (
                                <button
                                    key={`${sound.text}-${index}`}
                                    type="button"
                                    className="sph-audio-tile"
                                    onClick={() =>
                                        playSound(sound.audioUrl)
                                    }
                                    aria-label={`Play ${sound.text} sound`}
                                >
                                    <span className="sph-audio-text">
                                        {sound.text}
                                    </span>

                                    <span className="sph-audio-icon">
                                        🔊
                                    </span>
                                </button>
                            ))}
                        </div>
                    </div>
                )}

                {payload.Hint && !showAnswers && (
                    <div className="sph-hint">
                        💡 {payload.Hint}
                    </div>
                )}

                {showAnswers && (
                    <div
                        className={`sph-feedback ${
                            isCorrect
                                ? "sph-feedback-correct"
                                : "sph-feedback-wrong"
                        }`}
                    >
                        <strong>
                            {isCorrect
                                ? "Wonderful work! 🎉"
                                : `Correct sounds: ${correctAnswer}`}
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

export default SegmentPhonemes;
