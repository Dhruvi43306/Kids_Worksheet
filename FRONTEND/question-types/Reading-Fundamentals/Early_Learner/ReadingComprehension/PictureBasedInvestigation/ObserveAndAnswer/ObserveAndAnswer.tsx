
"use client";

import React, { useEffect, useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    SceneObjects?: string[];
    TargetIcon?: string;
    OptionCount?: number;
    VisualStyleName?: string;
    SceneComplexity?: string;
};

const ObserveAndAnswer: React.FC<QuestionRendererProps> = ({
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

    const targetIcon = payload.TargetIcon ?? "";
    const optionCount = Math.max(2, payload.OptionCount ?? 4);

    const correctAnswer = correctAnswers?.[0] ?? "";

    const [internalAnswer, setInternalAnswer] = useState("");

    const selectedAnswer =
        userAnswer !== undefined && userAnswer !== null
            ? String(userAnswer)
            : internalAnswer;

    useEffect(() => {
        setInternalAnswer("");
    }, [question.questionNumber]);

    const options = useMemo(() => {
        const correct = Number(correctAnswer);

        if (!Number.isFinite(correct)) return [];

        const result = new Set<number>([correct]);
        let offset = 1;

        while (result.size < optionCount) {
            result.add(Math.max(0, correct + offset));

            if (result.size < optionCount) {
                result.add(Math.max(0, correct - offset));
            }

            offset++;
        }

        return Array.from(result)
            .sort((a, b) => a - b)
            .map(String);
    }, [correctAnswer, optionCount]);

    const handleSelect = (value: string) => {
        if (showAnswers) return;

        setInternalAnswer(value);
        onAnswerChange(value);
    };

    const isCorrect =
        selectedAnswer.trim() !== "" &&
        selectedAnswer.trim() === correctAnswer.trim();

    if (!sceneObjects.length || !targetIcon || !correctAnswer) {
        return (
            <div className="oaa-ui-error">
                <span className="oaa-ui-error-icon">🖼️</span>
                <p>Picture activity data is not available.</p>
            </div>
        );
    }

    return (
        <section className="oaa-ui-container">

            {/* <header className="oaa-ui-header">
                <div className="oaa-ui-header-icon">🔍</div>

                <div className="oaa-ui-header-content">
                    <span className="oaa-ui-eyebrow">
                        OBSERVE AND ANSWER
                    </span>

                    <h3 className="oaa-ui-title">
                        Look Carefully!
                    </h3>

                    <p className="oaa-ui-subtitle">
                        {question.questionText ||
                            `How many ${targetIcon} can you find?`}
                    </p>
                </div>
            </header> */}

            <div className="oaa-ui-scene-card">
                <div className="oaa-ui-scene-top">
                    <span className="oaa-ui-scene-label">
                        <span>🌈</span>
                        {payload.VisualStyleName || "Picture Scene"}
                    </span>

                    <span className="oaa-ui-scene-count">
                        {sceneObjects.length} objects
                    </span>
                </div>

                <div className="oaa-ui-scene">
                    {sceneObjects.map((icon, index) => (
                        <div
                            className="oaa-ui-scene-item"
                            key={`${icon}-${index}`}
                            style={{
                                animationDelay: `${Math.min(index * 35, 500)}ms`
                            }}
                        >
                            <span>{icon}</span>
                        </div>
                    ))}
                </div>

                {/* <p className="oaa-ui-scene-hint">
                    👀 Observe all the pictures before answering.
                </p> */}
            </div>

            {/* <div className="oaa-ui-task"> */}
                {/* <div className="oaa-ui-target-icon">
                    {targetIcon}
                </div> */}

                {/* <div className="oaa-ui-task-text">
                    <span className="oaa-ui-task-label">
                        YOUR CHALLENGE
                    </span>

                    <h4>
                        Count the {targetIcon} pictures!
                    </h4>

                    <p>Choose the correct number below.</p>
                </div> */}
            {/* </div> */}

            <div className="oaa-ui-options-heading">
                <span>✏️</span>
                <h4>Select your answer</h4>
            </div>

            <div className="oaa-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct =
                        showAnswers && option === correctAnswer;
                    const incorrect =
                        showAnswers && selected && !correct;

                    return (
                        <button
                            type="button"
                            key={option}
                            disabled={showAnswers}
                            onClick={() => handleSelect(option)}
                            className={[
                                "oaa-ui-option",
                                selected && !showAnswers
                                    ? "oaa-ui-option-selected"
                                    : "",
                                correct ? "oaa-ui-option-correct" : "",
                                incorrect ? "oaa-ui-option-incorrect" : ""
                            ].filter(Boolean).join(" ")}
                        >
                            <span className="oaa-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span className="oaa-ui-option-number">
                                {option}
                            </span>

                            {correct && (
                                <span className="oaa-ui-option-status">
                                    ✓
                                </span>
                            )}

                            {incorrect && (
                                <span className="oaa-ui-option-status">
                                    ✕
                                </span>
                            )}
                        </button>
                    );
                })}
            </div>

            {!showAnswers && selectedAnswer === "" && (
                <p className="oaa-ui-bottom-hint">
                    💡 Take your time and count carefully!
                </p>
            )}

            {showAnswers && (
                <div
                    className={[
                        "oaa-ui-feedback",
                        isCorrect
                            ? "oaa-ui-feedback-success"
                            : "oaa-ui-feedback-error"
                    ].join(" ")}
                >
                    <span className="oaa-ui-feedback-icon">
                        {isCorrect ? "🎉" : "💡"}
                    </span>

                    <div>
                        <strong>
                            {isCorrect
                                ? "Excellent counting!"
                                : "Good try! Keep learning!"}
                        </strong>

                        <p>
                            {isCorrect
                                ? "You found the correct answer."
                                : `The correct answer is ${correctAnswer}.`}
                        </p>
                    </div>
                </div>
            )}
        </section>
    );
};

export default ObserveAndAnswer;
