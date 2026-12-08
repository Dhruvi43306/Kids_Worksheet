
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Story?: string;
    Question?: string;
    Options?: string[];
    HighlightedText?: string | null;
    ContextHint?: string | null;
};

const answerMatches = (
    value: string,
    correctAnswers: string[]
): boolean =>
    correctAnswers.some(
        answer =>
            answer.trim().toLowerCase() === value.trim().toLowerCase()
    );

export default function FindImpliedMeaning({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers
}: QuestionRendererProps) {
    const payload = data as Payload;
    const options = payload?.Options ?? [];
    const selectedAnswer = String(userAnswer ?? "");
    const isCorrect = answerMatches(selectedAnswer, correctAnswers);

    return (
        <div className="fim-ui-container">
            {/* <div className="fim-ui-heading">
                <span className="fim-ui-icon">💭</span>
                <div>
                    <h3>Find Implied Meaning</h3>
                    <p>Understand what the story is telling us indirectly.</p>
                </div>
            </div> */}

            <div className="fim-ui-story">
                <div className="fim-ui-story-label">📖 Story context</div>
                <p>{payload?.Story || question.questionText}</p>
            </div>

            {payload?.HighlightedText && (
                <div className="fim-ui-highlight">
                    <span>✨ Important words or action</span>
                    <strong>“{payload.HighlightedText}”</strong>
                </div>
            )}

            {/* {payload?.ContextHint && (
                <div className="fim-ui-hint">
                    <strong>💡 Think about the context</strong>
                    <p>{payload.ContextHint}</p>
                </div>
            )} */}

            <div className="fim-ui-question">
                <span className="fim-ui-question-number">
                    Question {question.questionNumber}
                </span>
                <h4>{payload?.Question || question.questionText}</h4>
            </div>

            <div className="fim-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct = answerMatches(option, correctAnswers);

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "fim-ui-option",
                                selected ? "fim-ui-option-selected" : "",
                                showAnswers && correct ? "fim-ui-option-correct" : "",
                                showAnswers && selected && !correct ? "fim-ui-option-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                        >
                            <span className="fim-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span className="fim-ui-option-text">{option}</span>

                            {showAnswers && correct && (
                                <span className="fim-ui-result-icon">✓</span>
                            )}

                            {showAnswers && selected && !correct && (
                                <span className="fim-ui-result-icon">✕</span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className={`fim-ui-feedback ${
                    isCorrect
                        ? "fim-ui-feedback-correct"
                        : "fim-ui-feedback-wrong"
                }`}>
                    <p>
                        {isCorrect
                            ? "Great thinking! You found the implied meaning."
                            : "Think about the highlighted words and the situation in the story."}
                    </p>

                    <div className="fim-ui-correct-answer">
                        <strong>Correct answer:</strong>{" "}
                        {correctAnswers[0] ?? "Not available"}
                    </div>
                </div>
            )}
        </div>
    );
}
