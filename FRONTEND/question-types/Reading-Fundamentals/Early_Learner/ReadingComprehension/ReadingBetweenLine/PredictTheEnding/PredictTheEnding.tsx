
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Story?: string;
    Question?: string;
    Options?: string[];
    StoryEnding?: string | null;
};

const answerMatches = (
    value: string,
    correctAnswers: string[]
): boolean =>
    correctAnswers.some(
        answer =>
            answer.trim().toLowerCase() === value.trim().toLowerCase()
    );

export default function PredictTheEnding({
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
        <div className="pte-ui-container">
            {/* <div className="pte-ui-heading">
                <span className="pte-ui-icon">🔮</span>
                <div>
                    <h3>Predict the Ending</h3>
                    <p>Use clues from the story to predict what happens next.</p>
                </div>
            </div> */}

            <div className="pte-ui-story">
                <div className="pte-ui-story-label">📖 Read the story</div>
                <p>{payload?.Story || question.questionText}</p>
            </div>

            {/* <div className="pte-ui-prediction">
                <span>🤔</span>
                <div>
                    <strong>What might happen next?</strong>
                    <p>Think about the events in the story.</p>
                </div>
            </div> */}

            <div className="pte-ui-question">
                <span className="pte-ui-question-number">
                    Question {question.questionNumber}
                </span>
                <h4>{payload?.Question || question.questionText}</h4>
            </div>

            <div className="pte-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct = answerMatches(option, correctAnswers);

                    return (
                        <button
                            type="button"
                            key={`${option}-${index}`}
                            className={[
                                "pte-ui-option",
                                selected ? "pte-ui-option-selected" : "",
                                showAnswers && correct ? "pte-ui-option-correct" : "",
                                showAnswers && selected && !correct ? "pte-ui-option-wrong" : ""
                            ].filter(Boolean).join(" ")}
                            onClick={() => onAnswerChange(option)}
                        >
                            <span className="pte-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>

                            <span className="pte-ui-option-text">{option}</span>

                            {showAnswers && correct && (
                                <span className="pte-ui-result-icon">✓</span>
                            )}

                            {showAnswers && selected && !correct && (
                                <span className="pte-ui-result-icon">✕</span>
                            )}
                        </button>
                    );
                })}
            </div>

            {showAnswers && (
                <div className={`pte-ui-feedback ${
                    isCorrect
                        ? "pte-ui-feedback-correct"
                        : "pte-ui-feedback-wrong"
                }`}>
                    <p>
                        {isCorrect
                            ? "Wonderful prediction! You understood the story clues."
                            : "Think about the events in the story and what is likely to happen next."}
                    </p>

                    <div className="pte-ui-correct-answer">
                        <strong>Correct answer:</strong>{" "}
                        {correctAnswers[0] ?? "Not available"}
                    </div>

                    {payload?.StoryEnding && (
                        <div className="pte-ui-ending">
                            <strong>Possible ending:</strong>{" "}
                            {payload.StoryEnding}
                        </div>
                    )}
                </div>
            )}
        </div>
    );
}
