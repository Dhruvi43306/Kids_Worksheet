
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

const WriteTheMissingLetter: React.FC<WritingFundamentalsProps> = (props) => {

    const { data, userAnswer, showAnswers, onAnswerChange } = props;

    const sequence = data.sequence ?? [];
    const missingPositions = data.missingPositions ?? [];

    const [answers, setAnswers] = useState<string[]>([]);

    useEffect(() => {
        setAnswers(parseWritingAnswer(userAnswer));
    }, [userAnswer, props.question?.questionNumber]);

    const correctAnswers = getWritingCorrectAnswers(props);

    const handleChange = (position: number, value: string) => {

        if (showAnswers) return;

        const answerIndex = missingPositions.indexOf(position);

        if (answerIndex === -1) return;

        const updated = [...answers];

        updated[answerIndex] = value.slice(-1).toLowerCase();

        setAnswers(updated);

        onAnswerChange(updated.join(","));
    };

    const isCorrect = (answerIndex: number) => {
        return answerMatches(
            answers[answerIndex] ?? "",
            correctAnswers.slice(answerIndex, answerIndex + 1)
        );
    };

    return (
        <div className="wml-container">

            <h3 className="wml-instruction">
                {data.instruction || "Write the missing lowercase letters."}
            </h3>

            <div className="wml-sequence">

                {sequence.map((letter, index) => {

                    const answerIndex = missingPositions.indexOf(index);
                    const isMissing = answerIndex !== -1;

                    const correct = isMissing && isCorrect(answerIndex);

                    return (
                        <div className="wml-item" key={index}>

                            {isMissing ? (

                                <input
                                    className={`wml-input ${
                                        showAnswers
                                            ? correct
                                                ? "wml-input-correct"
                                                : "wml-input-wrong"
                                            : ""
                                    }`}
                                    type="text"
                                    maxLength={1}
                                    value={answers[answerIndex] ?? ""}
                                    disabled={showAnswers}
                                    onChange={(e) =>
                                        handleChange(index, e.target.value)
                                    }
                                    placeholder="?"
                                    aria-label={`Missing letter ${answerIndex + 1}`}
                                />

                            ) : (

                                <span className="wml-given-letter">
                                    {letter}
                                </span>

                            )}

                            {showAnswers && isMissing && (
                                <span className="wml-correct-answer">
                                    Correct: {correctAnswers[answerIndex] ?? ""}
                                </span>
                            )}

                        </div>
                    );
                })}

            </div>

            {/* <p className="wml-help-text">
                Look at the letters before and after each blank.
            </p> */}

            {showAnswers && (
                <AnswerBox
                    answer={correctAnswers.join(", ")}
                />
            )}

        </div>
    );
};

export default WriteTheMissingLetter;
