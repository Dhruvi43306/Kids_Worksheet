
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

export default function PrefixAndSuffixChallenges({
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
    const correctAnswer = String(question.correctAnswer ?? "");

    const isCorrect =
        selectedAnswer.trim().toLowerCase() ===
        correctAnswer.trim().toLowerCase();

    const handleSelect = (value: string) => {
        setSelectedAnswer(value);
        onAnswerChange?.(value);
    };

    return (
        <div className="psc-container">
            <div className="psc-header">
                <span className="psc-number">
                    Question {question.questionNumber}
                </span>
                <span className="psc-label">Prefix & Suffix</span>
            </div>

            <h3 className="psc-question">
                {payload.Question || question.questionText}
            </h3>

            <div className="psc-building-area">
                {payload.Prefix && (
                    <div className="psc-part">
                        <span className="psc-part-label">Prefix</span>
                        <strong>{payload.Prefix}</strong>
                    </div>
                )}

                <div className="psc-part psc-root">
                    <span className="psc-part-label">Root word</span>
                    <strong>{payload.RootWord || "—"}</strong>
                </div>

                {payload.Suffix && (
                    <div className="psc-part psc-suffix">
                        <span className="psc-part-label">Suffix</span>
                        <strong>{payload.Suffix}</strong>
                    </div>
                )}
            </div>

            <div className="psc-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct =
                        option.toLowerCase() ===
                        correctAnswer.toLowerCase();

                    let className = "psc-option";

                    if (selected) className += " psc-selected";

                    if (showAnswers && correct) {
                        className += " psc-correct";
                    } else if (showAnswers && selected && !correct) {
                        className += " psc-incorrect";
                    }

                    return (
                        <button
                            key={`${option}-${index}`}
                            type="button"
                            className={className}
                            onClick={() => handleSelect(option)}
                            disabled={showAnswers}
                        >
                            <span className="psc-letter">
                                {String.fromCharCode(65 + index)}
                            </span>
                            {option}
                        </button>
                    );
                })}
            </div>

            {payload.Hint && !showAnswers && (
                <div className="psc-hint">
                    💡 <strong>Hint:</strong> {payload.Hint}
                </div>
            )}

            {showAnswers && (
                <div className="psc-feedback">
                    <strong className={isCorrect ? "psc-success" : "psc-error"}>
                        {isCorrect
                            ? "🎉 Correct answer!"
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
