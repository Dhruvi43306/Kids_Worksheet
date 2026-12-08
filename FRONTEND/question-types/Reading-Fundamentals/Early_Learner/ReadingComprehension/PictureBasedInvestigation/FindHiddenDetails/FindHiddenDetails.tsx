
"use client";

import React, { useEffect, useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    SceneObjects?: string[];
    HiddenTargets?: string[];
    HiddenDetailCount?: number;
    VisualStyleName?: string;
    SceneComplexity?: string;
};

const FindHiddenDetails: React.FC<QuestionRendererProps> = ({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}) => {
    const payload = data as unknown as Payload;

    const sceneObjects = Array.isArray(payload.SceneObjects)
        ? payload.SceneObjects
        : [];

    const hiddenTargets = Array.isArray(payload.HiddenTargets)
        ? payload.HiddenTargets
        : [];

    const expectedCount = payload.HiddenDetailCount ?? hiddenTargets.length;

    const correctItems = useMemo(() => {
        const fromAnswers = (correctAnswers ?? [])
            .flatMap(answer => String(answer).split(","))
            .map(value => value.trim())
            .filter(Boolean);

        return fromAnswers.length ? fromAnswers : hiddenTargets;
    }, [correctAnswers, hiddenTargets]);

    const [internalAnswer, setInternalAnswer] = useState<string[]>([]);

    useEffect(() => {
        setInternalAnswer([]);
    }, [question.questionNumber]);

    const selectedItems: string[] = Array.isArray(userAnswer)
        ? userAnswer.map(String)
        : typeof userAnswer === "string" && userAnswer.length
            ? userAnswer.split(",").filter(Boolean)
            : internalAnswer;

    const handleToggle = (icon: string) => {
        if (showAnswers) return;

        const updated = selectedItems.includes(icon)
            ? selectedItems.filter(item => item !== icon)
            : [...selectedItems, icon];

        setInternalAnswer(updated);
        onAnswerChange(updated);
    };

    const isCorrect =
        selectedItems.length === correctItems.length &&
        correctItems.every(item => selectedItems.includes(item));

    if (!sceneObjects.length || !correctItems.length) {
        return (
            <div className="fhd-ui-error">
                <span>🔎</span>
                <p>Hidden details activity data is not available.</p>
            </div>
        );
    }

    return (
        <section className="fhd-ui-container">
            {/* <header className="fhd-ui-header">
                <div className="fhd-ui-header-icon">🕵️</div>

                <div>
                    <span className="fhd-ui-eyebrow">
                        FIND HIDDEN DETAILS
                    </span>

                    <h3 className="fhd-ui-title">
                        Become a Picture Detective!
                    </h3>

                    <p className="fhd-ui-subtitle">
                        Look closely at the picture and find the special details.
                    </p>
                </div>
            </header> */}

            <div className="fhd-ui-instruction">
                <span className="fhd-ui-instruction-icon">👀</span>

                <div>
                    <strong>What should you find?</strong>
                    <p>
                        Select {expectedCount} {expectedCount === 1 ? "detail" : "details"} from the picture.
                    </p>
                </div>
            </div>

            <div className="fhd-ui-scene-card">
                <div className="fhd-ui-scene-heading">
                    <span>🌈 {payload.VisualStyleName || "Picture Scene"}</span>
                    <span className="fhd-ui-scene-count">
                        {sceneObjects.length} objects
                    </span>
                </div>

                <div className="fhd-ui-scene">
                    {sceneObjects.map((icon, index) => {
                        const selected = selectedItems.includes(icon);
                        const correct = showAnswers && correctItems.includes(icon);
                        const incorrect = showAnswers && selected && !correct;

                        return (
                            <button
                                type="button"
                                key={`${icon}-${index}`}
                                disabled={showAnswers}
                                onClick={() => handleToggle(icon)}
                                className={[
                                    "fhd-ui-object",
                                    selected && !showAnswers ? "fhd-ui-object-selected" : "",
                                    correct ? "fhd-ui-object-correct" : "",
                                    incorrect ? "fhd-ui-object-incorrect" : ""
                                ].filter(Boolean).join(" ")}
                                aria-pressed={selected}
                                aria-label={`Select picture object ${index + 1}`}
                            >
                                <span className="fhd-ui-object-icon">{icon}</span>

                                {selected && !showAnswers && (
                                    <span className="fhd-ui-object-check">✓</span>
                                )}

                                {correct && (
                                    <span className="fhd-ui-object-check">✓</span>
                                )}

                                {incorrect && (
                                    <span className="fhd-ui-object-check">✕</span>
                                )}
                            </button>
                        );
                    })}
                </div>

                {/* <div className="fhd-ui-scene-footer">
                    <span>💡</span>
                    Tap a picture to select or deselect it.
                </div> */}
            </div>

            <div className="fhd-ui-selection">
                <div className="fhd-ui-selection-heading">
                    <strong>Your selected details</strong>
                    <span>
                        {selectedItems.length} / {expectedCount}
                    </span>
                </div>

                <div className="fhd-ui-selected-list">
                    {selectedItems.length ? (
                        selectedItems.map((icon, index) => (
                            <span
                                className="fhd-ui-selected-item"
                                key={`${icon}-${index}`}
                            >
                                {icon}
                            </span>
                        ))
                    ) : (
                        <span className="fhd-ui-empty">
                            Your selected pictures will appear here.
                        </span>
                    )}
                </div>
            </div>

            {showAnswers && (
                <div
                    className={[
                        "fhd-ui-feedback",
                        isCorrect ? "fhd-ui-feedback-success" : "fhd-ui-feedback-error"
                    ].join(" ")}
                >
                    <span className="fhd-ui-feedback-icon">
                        {isCorrect ? "🎉" : "💡"}
                    </span>

                    <div>
                        <strong>
                            {isCorrect ? "Amazing detective work!" : "Good try, detective!"}
                        </strong>

                        <p>
                            {isCorrect
                                ? "You found all the correct details."
                                : `Correct details: ${correctItems.join(" ")}`}
                        </p>
                    </div>
                </div>
            )}
        </section>
    );
};

export default FindHiddenDetails;
