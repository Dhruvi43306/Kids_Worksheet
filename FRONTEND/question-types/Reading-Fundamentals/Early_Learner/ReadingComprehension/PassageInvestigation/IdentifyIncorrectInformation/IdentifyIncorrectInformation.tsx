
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

export default function IdentifyIncorrectInformation({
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
        <div className="iii-ui-container">
            <div className="iii-ui-header">
                <span className="iii-ui-number">
                    Question {question.questionNumber}
                </span>
                <h3>🧐 Identify Incorrect Information</h3>
            </div>

            <div className="iii-ui-passage">
                <h4>📖 Read carefully</h4>
                <p>{payload.Passage}</p>
            </div>

            <div className="iii-ui-instruction">
                Find the statement that does not match the passage.
            </div>

            <div className="iii-ui-question">
                {payload.Question || question.questionText}
            </div>

            <div className="iii-ui-options">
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
                                "iii-ui-option",
                                isSelected ? "iii-ui-selected" : "",
                                isCorrect ? "iii-ui-correct" : "",
                                isWrong ? "iii-ui-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                            disabled={showAnswers}
                        >
                            <span className="iii-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>
                            <span>{option}</span>
                            {isCorrect && <span className="iii-ui-status">✓</span>}
                            {isWrong && <span className="iii-ui-status">✗</span>}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className="iii-ui-feedback">
                    <div className="iii-ui-correct-answer">
                        <strong>Incorrect information:</strong> {correctAnswer || "Not available"}
                    </div>

                    {payload.Evidence && (
                        <div className="iii-ui-evidence">
                            <strong>What the passage says:</strong>
                            <p>{payload.Evidence}</p>
                        </div>
                    )}

                    {payload.Explanation && (
                        <p className="iii-ui-explanation">
                            💡 {payload.Explanation}
                        </p>
                    )}
                </div>
            )}
        </div>
    );
}
