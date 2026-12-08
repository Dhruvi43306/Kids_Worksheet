
"use client";

import React, { useEffect, useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    Sequence?: string[];
    Options?: string[];
    PredictionComplexity?: number;
    VisualStyleName?: string;
    SceneComplexity?: string;
};

const PicturePrediction: React.FC<QuestionRendererProps> = ({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}) => {
    const payload = data as unknown as Payload;

    const sequence = Array.isArray(payload.Sequence)
        ? payload.Sequence
        : [];

    const backendOptions = Array.isArray(payload.Options)
        ? payload.Options
        : [];

    const correctAnswer = correctAnswers?.[0] ?? "";

    const [internalAnswer, setInternalAnswer] = useState("");

    useEffect(() => {
        setInternalAnswer("");
    }, [question.questionNumber]);

    const selectedAnswer =
        userAnswer !== undefined && userAnswer !== null
            ? String(userAnswer)
            : internalAnswer;

    const options = useMemo(() => {
        const result = [...new Set(backendOptions)];

        // Preserve the backend-provided options.
        // Add the correct answer only if it is missing.
        if (correctAnswer && !result.includes(correctAnswer)) {
            result.push(correctAnswer);
        }

        return result;
    }, [backendOptions, correctAnswer]);

    const handleSelect = (value: string) => {
        if (showAnswers) return;

        setInternalAnswer(value);
        onAnswerChange(value);
    };

    const isCorrect =
        selectedAnswer.trim() !== "" &&
        selectedAnswer.trim() === correctAnswer.trim();

    if (!sequence.length || !options.length || !correctAnswer) {
        return (
            <div className="pp-ui-error">
                <span>🧩</span>
                <p>Picture prediction activity data is not available.</p>
            </div>
        );
    }

    return (
        <section className="pp-ui-container">
            {/* <header className="pp-ui-header">
                <div className="pp-ui-header-icon">🔮</div>

                <div> */}
                    {/* <span className="pp-ui-eyebrow">
                        PICTURE PREDICTION
                    </span> */}

                    {/* <h3 className="pp-ui-title">
                        What Comes Next?
                    </h3> */}

                    {/* <p className="pp-ui-subtitle">
                        Look at the pictures carefully and predict the next picture.
                    </p> */}
                {/* </div>
            </header> */}

            <div className="pp-ui-instruction">
                <span>🧠</span>
                <div>
                    <strong>Think and predict!</strong>
                    <p>Observe the sequence and choose what should come next.</p>
                </div>
            </div>

            <div className="pp-ui-sequence-card">
                <div className="pp-ui-sequence-heading">
                    <span>🌈 {payload.VisualStyleName || "Picture Sequence"}</span>

                    {payload.SceneComplexity && (
                        <span className="pp-ui-complexity">
                            {payload.SceneComplexity}
                        </span>
                    )}
                </div>

                <div className="pp-ui-sequence">
                    {sequence.map((icon, index) => (
                        <React.Fragment key={`${icon}-${index}`}>
                            <div className="pp-ui-sequence-item">
                                <span className="pp-ui-sequence-icon">
                                    {icon}
                                </span>

                                <span className="pp-ui-sequence-number">
                                    {index + 1}
                                </span>
                            </div>

                            {index < sequence.length - 1 && (
                                <span className="pp-ui-sequence-arrow">
                                    →
                                </span>
                            )}
                        </React.Fragment>
                    ))}

                    <span className="pp-ui-sequence-arrow">→</span>

                    <div className="pp-ui-missing">
                        {showAnswers ? (
                            <span>{correctAnswer}</span>
                        ) : (
                            <span>?</span>
                        )}
                    </div>
                </div>

                <p className="pp-ui-sequence-hint">
                    The missing picture belongs in the last box.
                </p>
            </div>

            <div className="pp-ui-options-heading">
                <span>🎯</span>
                <h4>Choose the next picture</h4>
            </div>

            <div className="pp-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct =
                        showAnswers && option === correctAnswer;
                    const incorrect =
                        showAnswers && selected && !correct;

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            disabled={showAnswers}
                            onClick={() => handleSelect(option)}
                            className={[
                                "pp-ui-option",
                                selected && !showAnswers
                                    ? "pp-ui-option-selected"
                                    : "",
                                correct ? "pp-ui-option-correct" : "",
                                incorrect ? "pp-ui-option-incorrect" : ""
                            ].filter(Boolean).join(" ")}
                        >
                            <span className="pp-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span className="pp-ui-option-icon">
                                {option}
                            </span>

                            {correct && (
                                <span className="pp-ui-option-status">✓</span>
                            )}

                            {incorrect && (
                                <span className="pp-ui-option-status">✕</span>
                            )}
                        </button>
                    );
                })}
            </div>

            {!showAnswers && selectedAnswer === "" && (
                <p className="pp-ui-bottom-hint">
                    💡 Look for the picture pattern before choosing.
                </p>
            )}

            {showAnswers && (
                <div
                    className={[
                        "pp-ui-feedback",
                        isCorrect
                            ? "pp-ui-feedback-success"
                            : "pp-ui-feedback-error"
                    ].join(" ")}
                >
                    <span className="pp-ui-feedback-icon">
                        {isCorrect ? "🎉" : "💡"}
                    </span>

                    <div>
                        <strong>
                            {isCorrect
                                ? "Excellent prediction!"
                                : "Good try! Keep thinking!"}
                        </strong>

                        <p>
                            {isCorrect
                                ? "You found what comes next."
                                : `The correct next picture is ${correctAnswer}.`}
                        </p>
                    </div>
                </div>
            )}
        </section>
    );
};

export default PicturePrediction;
