
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    QuestionKind?: string;
    Question?: string;
    Sentence?: string;
    TargetWord?: string;
    Options?: string[];
    Hint?: string;
    Explanation?: string;
};

const answerMatches = (value: string, correctAnswers: string[]): boolean =>
    correctAnswers.some(
        answer => answer.trim().toLowerCase() === value.trim().toLowerCase()
    );

export default function ChooseTheBestWord({
    question,
    data,
    showAnswers,
    userAnswer,
    onAnswerChange,
    correctAnswers = []
}: QuestionRendererProps) {
    const payload = data as Payload;
    const options = payload?.Options ?? [];
    const selectedAnswer = typeof userAnswer === "string" ? userAnswer : "";
    const isCorrect = answerMatches(selectedAnswer, correctAnswers);

    return (
        <div className="cbw-ui-container">
            <div className="cbw-ui-header">
                <span className="cbw-ui-number">
                    Question {question.questionNumber}
                </span>
                {/* <h3 className="cbw-ui-title">Choose the Best Word</h3> */}
            </div>

            <p className="cbw-ui-instruction">
                {payload?.Question ?? question.questionText}
            </p>

            <div className="cbw-ui-sentence">
                {payload?.Sentence ?? "Complete the sentence."}
            </div>

            {options.length > 0 && (
                <div className="cbw-ui-options">
                    {options.map((option, index) => {
                        const selected = selectedAnswer === option;
                        const correct = showAnswers && correctAnswers.some(
                            answer => answer.toLowerCase() === option.toLowerCase()
                        );

                        return (
                            <button
                                key={`${option}-${index}`}
                                type="button"
                                className={`cbw-ui-option
                                    ${selected ? "cbw-ui-selected" : ""}
                                    ${correct ? "cbw-ui-correct" : ""}
                                    ${showAnswers && selected && !isCorrect ? "cbw-ui-wrong" : ""}
                                `}
                                onClick={() => onAnswerChange(option)}
                                disabled={showAnswers}
                            >
                                <span className="cbw-ui-option-letter">
                                    {String.fromCharCode(65 + index)}
                                </span>
                                <span>{option}</span>
                            </button>
                        );
                    })}
                </div>
            )}

            {/* {payload?.Hint && (
                <div className="cbw-ui-hint">
                    <strong>Hint:</strong> {payload.Hint}
                </div>
            )} */}

            {showAnswers && (
                <div className={`cbw-ui-feedback ${isCorrect ? "cbw-ui-feedback-correct" : "cbw-ui-feedback-wrong"}`}>
                    <strong>
                        Correct answer: {correctAnswers[0] ?? "Not available"}
                    </strong>
                    {payload?.Explanation && (
                        <p>{payload.Explanation}</p>
                    )}
                </div>
            )}
        </div>
    );
}
