
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Passage?: string;
    Question?: string;
    Statement?: string;
    Options?: string[];
    Evidence?: string;
    Explanation?: string;
};

const answerMatches = (value: string, correctAnswers: string[]): boolean =>
    correctAnswers.some(
        answer => answer.trim().toLowerCase() === value.trim().toLowerCase()
    );

export default function FindSupportingSentence({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}: QuestionRendererProps) {
    const payload = (data ?? {}) as Payload;
    const options = payload.Options ?? [];
    const selectedAnswer = userAnswer ?? "";
    const correctAnswer = correctAnswers?.[0] ?? "";

    return (
        <div className="fss-ui-container">
            <div className="fss-ui-header">
                <span className="fss-ui-number">
                    Question {question.questionNumber}
                </span>
                <h3>📚 Find Supporting Sentences</h3>
            </div>

            <div className="fss-ui-passage">
                <h4>📖 Read the passage</h4>
                <p>{payload.Passage}</p>
            </div>

            {payload.Statement && (
                <div className="fss-ui-statement">
                    <strong>Main idea:</strong>
                    <p>{payload.Statement}</p>
                </div>
            )}

            <div className="fss-ui-question">
                {payload.Question || question.questionText}
            </div>

            <div className="fss-ui-options">
                {options.map((option, index) => {
                    const isSelected = selectedAnswer === option;
                    const isCorrect =
                        showAnswers && answerMatches(option, correctAnswers ?? []);
                    const isWrong =
                        showAnswers && isSelected && !isCorrect;

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "fss-ui-option",
                                isSelected ? "fss-ui-selected" : "",
                                isCorrect ? "fss-ui-correct" : "",
                                isWrong ? "fss-ui-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                            disabled={showAnswers}
                        >
                            <span className="fss-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>
                            <span>{option}</span>
                            {isCorrect && <span className="fss-ui-status">✓</span>}
                            {isWrong && <span className="fss-ui-status">✗</span>}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className="fss-ui-feedback">
                    <div className="fss-ui-correct-answer">
                        <strong>Supporting sentence:</strong> {correctAnswer || "Not available"}
                    </div>

                    {payload.Evidence && (
                        <div className="fss-ui-evidence">
                            <strong>Text evidence:</strong>
                            <p>{payload.Evidence}</p>
                        </div>
                    )}

                    {payload.Explanation && (
                        <p className="fss-ui-explanation">
                            💡 {payload.Explanation}
                        </p>
                    )}
                </div>
            )}
        </div>
    );
}
