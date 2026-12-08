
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

function renderUnderlinedWord(sentence: string) {
    const parts = sentence.split(/(<b>.*?<\/b>)/gi);

    return parts.map((part, index) => {
        const match = part.match(/^<b>(.*?)<\/b>$/i);

        if (match) {
            return (
                <span className="ruw-ui-target-word" key={index}>
                    {match[1]}
                </span>
            );
        }

        return <React.Fragment key={index}>{part}</React.Fragment>;
    });
}

export default function ReplaceTheUnderlinedWord({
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
    const sentence = payload?.Sentence ?? "";

    return (
        <div className="ruw-ui-container">
            <div className="ruw-ui-header">
                <span className="ruw-ui-number">
                    Question {question.questionNumber}
                </span>
                {/* <h3 className="ruw-ui-title">Replace the Underlined Word</h3> */}
            </div>

            <p className="ruw-ui-instruction">
                {payload?.Question ?? question.questionText}
            </p>

            <div className="ruw-ui-sentence">
                {renderUnderlinedWord(sentence)}
            </div>

            <p className="ruw-ui-subtext">
                Choose another word with a similar meaning.
            </p>

            <div className="ruw-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct = showAnswers && correctAnswers.some(
                        answer => answer.toLowerCase() === option.toLowerCase()
                    );

                    return (
                        <button
                            key={`${option}-${index}`}
                            type="button"
                            className={`ruw-ui-option
                                ${selected ? "ruw-ui-selected" : ""}
                                ${correct ? "ruw-ui-correct" : ""}
                                ${showAnswers && selected && !isCorrect ? "ruw-ui-wrong" : ""}
                            `}
                            onClick={() => onAnswerChange(option)}
                            disabled={showAnswers}
                        >
                            <span className="ruw-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>
                            {option}
                        </button>
                    );
                })}
            </div>

            {/* {payload?.Hint && (
                <div className="ruw-ui-hint">
                    <strong>Hint:</strong> {payload.Hint}
                </div>
            )} */}

            {showAnswers && (
                <div className={`ruw-ui-feedback ${isCorrect ? "ruw-ui-feedback-correct" : "ruw-ui-feedback-wrong"}`}>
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
