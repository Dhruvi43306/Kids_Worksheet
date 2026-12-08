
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

export default function BuildWordsFromRoots({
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
        <div className="bwr-container">
            <div className="bwr-header">
                <span className="bwr-number">
                    Question {question.questionNumber}
                </span>
                <span className="bwr-label">Word Builder</span>
            </div>

            <h3 className="bwr-question">
                {payload.Question || question.questionText}
            </h3>

            {payload.RootWord && (
                <div className="bwr-word-display">
                    <span className="bwr-root">
                        {payload.RootWord}
                    </span>

                    {payload.Suffix && (
                        <>
                            <span className="bwr-plus">+</span>
                            <span className="bwr-affix">
                                {payload.Suffix}
                            </span>
                        </>
                    )}

                    {payload.Prefix && (
                        <>
                            <span className="bwr-plus">+</span>
                            <span className="bwr-affix">
                                {payload.Prefix}
                            </span>
                        </>
                    )}

                    <span className="bwr-plus">=</span>
                    <span className="bwr-question-mark">?</span>
                </div>
            )}

            <div className="bwr-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct =
                        option.toLowerCase() ===
                        correctAnswer.toLowerCase();

                    let className = "bwr-option";

                    if (selected) className += " bwr-selected";

                    if (showAnswers && correct) {
                        className += " bwr-correct";
                    } else if (showAnswers && selected && !correct) {
                        className += " bwr-incorrect";
                    }

                    return (
                        <button
                            key={`${option}-${index}`}
                            type="button"
                            className={className}
                            onClick={() => handleSelect(option)}
                            disabled={showAnswers}
                        >
                            <span className="bwr-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>
                            <span>{option}</span>
                        </button>
                    );
                })}
            </div>

            {payload.Hint && !showAnswers && (
                <div className="bwr-hint">
                    💡 <strong>Hint:</strong> {payload.Hint}
                </div>
            )}

            {showAnswers && (
                <div className="bwr-feedback">
                    <div className={isCorrect ? "bwr-success" : "bwr-error"}>
                        {isCorrect
                            ? "🎉 Excellent! Correct answer."
                            : `Correct answer: ${correctAnswer}`}
                    </div>

                    {payload.Explanation && (
                        <p>{payload.Explanation}</p>
                    )}
                </div>
            )}
        </div>
    );
}
