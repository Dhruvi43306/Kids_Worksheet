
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

export default function FindEvidenceInText({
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
        <div className="fet-ui-container">
            <div className="fet-ui-header">
                <span className="fet-ui-number">
                    Question {question.questionNumber}
                </span>
                <h3>🔎 Find Evidence in the Text</h3>
            </div>

            <div className="fet-ui-passage">
                <h4>📖 Read the passage</h4>
                <p>{payload.Passage}</p>
            </div>

            {payload.Statement && (
                <div className="fet-ui-statement">
                    <strong>Statement:</strong>
                    <p>{payload.Statement}</p>
                </div>
            )}

            <div className="fet-ui-question">
                {payload.Question || question.questionText}
            </div>

            <div className="fet-ui-options">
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
                                "fet-ui-option",
                                isSelected ? "fet-ui-selected" : "",
                                isCorrect ? "fet-ui-correct" : "",
                                isWrong ? "fet-ui-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                            disabled={showAnswers}
                        >
                            <span className="fet-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>
                            <span>{option}</span>
                            {isCorrect && <span className="fet-ui-status">✓</span>}
                            {isWrong && <span className="fet-ui-status">✗</span>}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className="fet-ui-feedback">
                    <div className="fet-ui-correct-answer">
                        <strong>Correct answer:</strong> {correctAnswer || "Not available"}
                    </div>

                    {payload.Evidence && (
                        <div className="fet-ui-evidence">
                            <strong>Evidence from the passage:</strong>
                            <p>{payload.Evidence}</p>
                        </div>
                    )}

                    {payload.Explanation && (
                        <p className="fet-ui-explanation">
                            💡 {payload.Explanation}
                        </p>
                    )}
                </div>
            )}
        </div>
    );
}
