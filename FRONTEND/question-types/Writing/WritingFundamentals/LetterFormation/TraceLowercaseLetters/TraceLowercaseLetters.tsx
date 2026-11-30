
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

const TraceLowercaseLetters: React.FC<WritingFundamentalsProps> = (props) => {

    const { data, userAnswer, showAnswers, onAnswerChange } = props;

    const letters = data.letters ?? [];

    const [answers, setAnswers] = useState<string[]>([]);

    useEffect(() => {
        setAnswers(parseWritingAnswer(userAnswer));
    }, [userAnswer, props.question?.questionNumber]);

    const correctAnswers = getWritingCorrectAnswers(props);

    const handleChange = (index: number, value: string) => {

        if (showAnswers) return;

        const updated = [...answers];

        updated[index] = value.slice(-1).toLowerCase();

        setAnswers(updated);

        onAnswerChange(updated.join(","));
    };

    const isCorrect = (index: number) => {
        return answerMatches(
            answers[index] ?? "",
            correctAnswers.slice(index, index + 1)
        );
    };

    return (
        <div className="tll-container">

            <h3 className="tll-instruction">
                {data.instruction || "Trace the lowercase letters."}
            </h3>

            <div className="tll-grid">

                {letters.map((letter, index) => {

                    const correct = isCorrect(index);

                    return (
                        <div className="tll-card" key={`${letter}-${index}`}>

                            {/* <div className="tll-letter-label">
                                Letter {index + 1}
                            </div> */}

                            <div className="tll-tracing-area">

                                {data.showLetterHint && (
                                    <span className="tll-hint">
                                        {letter}
                                    </span>
                                )}

                                <span className="tll-trace-letter">
                                    {letter}
                                </span>

                            </div>

                            {/* {data.showTracingGuide && (
                                <div className="tll-guide">
                                    Follow the letter shape
                                </div>
                            )} */}

                            <input
                                className={`tll-answer-input ${
                                    showAnswers
                                        ? correct
                                            ? "tll-input-correct"
                                            : "tll-input-wrong"
                                        : ""
                                }`}
                                type="text"
                                maxLength={1}
                                value={answers[index] ?? ""}
                                disabled={showAnswers}
                                onChange={(e) =>
                                    handleChange(index, e.target.value)
                                }
                                placeholder="Write here"
                                aria-label={`Write letter ${index + 1}`}
                            />

                            {showAnswers && (
                                <div className="tll-correct-answer">
                                    Correct letter: {correctAnswers[index] ?? letter}
                                </div>
                            )}

                        </div>
                    );
                })}

            </div>

            {showAnswers && (
                <AnswerBox
                    answer={correctAnswers.join(", ")}
                />
            )}

        </div>
    );
};

export default TraceLowercaseLetters;
