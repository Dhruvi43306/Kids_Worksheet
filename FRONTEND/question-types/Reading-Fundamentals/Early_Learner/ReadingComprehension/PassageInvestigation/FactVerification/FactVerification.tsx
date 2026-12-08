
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

export default function FactVerification({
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
        <div className="fv-ui-container">
            <div className="fv-ui-header">
                <span className="fv-ui-number">
                    Question {question.questionNumber}
                </span>
                <h3>✅ Fact Verification</h3>
            </div>

            <div className="fv-ui-passage">
                <h4>📖 Read the passage</h4>
                <p>{payload.Passage}</p>
            </div>

            <div className="fv-ui-statement">
                <span className="fv-ui-statement-label">Check this statement</span>
                <p>{payload.Statement}</p>
            </div>

            <div className="fv-ui-question">
                {payload.Question || question.questionText}
            </div>

            <div className="fv-ui-options">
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
                                "fv-ui-option",
                                isSelected ? "fv-ui-selected" : "",
                                isCorrect ? "fv-ui-correct" : "",
                                isWrong ? "fv-ui-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                            disabled={showAnswers}
                        >
                            <span className="fv-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>
                            <span>{option}</span>
                            {isCorrect && <span className="fv-ui-status">✓</span>}
                            {isWrong && <span className="fv-ui-status">✗</span>}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className="fv-ui-feedback">
                    <div className="fv-ui-correct-answer">
                        <strong>Correct classification:</strong> {correctAnswer || "Not available"}
                    </div>

                    {payload.Evidence && (
                        <div className="fv-ui-evidence">
                            <strong>Evidence from the passage:</strong>
                            <p>{payload.Evidence}</p>
                        </div>
                    )}

                    {payload.Explanation && (
                        <p className="fv-ui-explanation">
                            💡 {payload.Explanation}
                        </p>
                    )}
                </div>
            )}
        </div>
    );
}
