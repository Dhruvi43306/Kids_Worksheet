
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

const CopyTheGivenLetter: React.FC<WritingFundamentalsProps> = (props) => {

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
        <div className="cgl-container">

            <h3 className="cgl-instruction">
                {data.instruction || "Look at the letters and copy them."}
            </h3>

            <div className="cgl-grid">

                {letters.map((letter, index) => {

                    const correct = isCorrect(index);

                    return (
                        <div className="cgl-card" key={`${letter}-${index}`}>

                            {/* <span className="cgl-label">
                                Given letter
                            </span> */}

                            <div className="cgl-target-letter">
                                {letter}
                            </div>
{/* 
                            {data.showLetterHint && (
                                <p className="cgl-hint">
                                    Look carefully at the letter.
                                </p>
                            )} */}

                            <label className="cgl-answer-label">
                                Write the same letter
                            </label>

                            <input
                                className={`cgl-answer-input ${
                                    showAnswers
                                        ? correct
                                            ? "cgl-input-correct"
                                            : "cgl-input-wrong"
                                        : ""
                                }`}
                                type="text"
                                maxLength={1}
                                value={answers[index] ?? ""}
                                disabled={showAnswers}
                                onChange={(e) =>
                                    handleChange(index, e.target.value)
                                }
                                placeholder="?"
                                aria-label={`Copy letter ${index + 1}`}
                            />

                            {showAnswers && (
                                <p className="cgl-correct-answer">
                                    Correct answer: {correctAnswers[index] ?? letter}
                                </p>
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

export default CopyTheGivenLetter;
