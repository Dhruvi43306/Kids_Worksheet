
"use client";

import React, { useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type WordBuildingPayload = {
    QuestionKind?: string;
    Question?: string;
    RootWord?: string;
    Prefix?: string;
    Suffix?: string;
    WordParts?: string[];
    Options?: string[];
    Hint?: string;
    Explanation?: string;
};

export default function CreateNewWords({
    question,
    showAnswers,
    onAnswerChange,
}: QuestionRendererProps) {
    const payload = useMemo<WordBuildingPayload>(() => {
        try {
            return JSON.parse(question.questionDataJson || "{}");
        } catch {
            return {};
        }
    }, [question.questionDataJson]);

    const [selectedAnswer, setSelectedAnswer] = useState("");

    const options = payload.Options ?? [];
    const wordParts = payload.WordParts ?? [];
    const correctAnswer = String(question.correctAnswer ?? "");

    const isCorrect =
        selectedAnswer.trim().toLowerCase() ===
        correctAnswer.trim().toLowerCase();

    const handleSelect = (value: string) => {
        setSelectedAnswer(value);
        onAnswerChange?.(value);
    };

    return (
        <div className="cnw-container">
            <div className="cnw-header">
                <span className="cnw-number">
                    Question {question.questionNumber}
                </span>
                <span className="cnw-label">Create New Words</span>
            </div>

            <h3 className="cnw-question">
                {payload.Question || question.questionText}
            </h3>

            <div className="cnw-parts-area">
                <span className="cnw-parts-heading">
                    Join these word parts
                </span>

                <div className="cnw-parts">
                    {wordParts.map((part, index) => (
                        <React.Fragment key={`${part}-${index}`}>
                            {index > 0 && (
                                <span className="cnw-plus">+</span>
                            )}
                            <span className="cnw-part">{part}</span>
                        </React.Fragment>
                    ))}

                    <span className="cnw-equals">=</span>
                    <span className="cnw-result">?</span>
                </div>
            </div>

            <div className="cnw-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct =
                        option.toLowerCase() ===
                        correctAnswer.toLowerCase();

                    let className = "cnw-option";

                    if (selected) className += " cnw-selected";

                    if (showAnswers && correct) {
                        className += " cnw-correct";
                    } else if (showAnswers && selected && !correct) {
                        className += " cnw-incorrect";
                    }

                    return (
                        <button
                            key={`${option}-${index}`}
                            type="button"
                            className={className}
                            onClick={() => handleSelect(option)}
                            disabled={showAnswers}
                        >
                            <span className="cnw-letter">
                                {String.fromCharCode(65 + index)}
                            </span>
                            {option}
                        </button>
                    );
                })}
            </div>

            {payload.Hint && !showAnswers && (
                <div className="cnw-hint">
                    💡 <strong>Hint:</strong> {payload.Hint}
                </div>
            )}

            {showAnswers && (
                <div className="cnw-feedback">
                    <strong className={isCorrect ? "cnw-success" : "cnw-error"}>
                        {isCorrect
                            ? "🌟 Wonderful! You made the correct word."
                            : `Correct answer: ${correctAnswer}`}
                    </strong>

                    {payload.Explanation && (
                        <p>{payload.Explanation}</p>
                    )}
                </div>
            )}
        </div>
    );
}
