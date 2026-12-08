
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

function renderHighlightedWord(sentence: string, targetWord: string) {
    if (!targetWord.trim()) {
        return sentence;
    }

    const escapedWord = targetWord.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");
    const regex = new RegExp(`(${escapedWord})`, "gi");
    const parts = sentence.split(regex);

    return parts.map((part, index) =>
        part.toLowerCase() === targetWord.toLowerCase() ? (
            <span className="gmc-ui-target-word" key={index}>
                {part}
            </span>
        ) : (
            <React.Fragment key={index}>{part}</React.Fragment>
        )
    );
}

export default function GuessMeaningFromContext({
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
        <div className="gmc-ui-container">
            <div className="gmc-ui-header">
                <span className="gmc-ui-number">
                    Question {question.questionNumber}
                </span>
                {/* <h3 className="gmc-ui-title">Guess Meaning from Context</h3> */}
            </div>

            <p className="gmc-ui-instruction">
                {payload?.Question ?? question.questionText}
            </p>

            <div className="gmc-ui-word-card">
                <span className="gmc-ui-word-label">Read the sentence</span>
                <p className="gmc-ui-sentence">
                    {renderHighlightedWord(
                        payload?.Sentence ?? "",
                        payload?.TargetWord ?? ""
                    )}
                </p>
            </div>

            <div className="gmc-ui-options">
                {options.map((option, index) => {
                    const selected = selectedAnswer === option;
                    const correct = showAnswers && correctAnswers.some(
                        answer => answer.toLowerCase() === option.toLowerCase()
                    );

                    return (
                        <button
                            key={`${option}-${index}`}
                            type="button"
                            className={`gmc-ui-option
                                ${selected ? "gmc-ui-selected" : ""}
                                ${correct ? "gmc-ui-correct" : ""}
                                ${showAnswers && selected && !isCorrect ? "gmc-ui-wrong" : ""}
                            `}
                            onClick={() => onAnswerChange(option)}
                            disabled={showAnswers}
                        >
                            <span className="gmc-ui-option-letter">
                                {String.fromCharCode(65 + index)}
                            </span>
                            {option}
                        </button>
                    );
                })}
            </div>

            {/* {payload?.Hint && (
                <div className="gmc-ui-hint">
                    <strong>Hint:</strong> {payload.Hint}
                </div>
            )} */}

            {showAnswers && (
                <div className={`gmc-ui-feedback ${isCorrect ? "gmc-ui-feedback-correct" : "gmc-ui-feedback-wrong"}`}>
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
