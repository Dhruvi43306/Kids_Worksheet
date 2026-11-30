
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

const IdentifyWriteTheGivenLetter: React.FC<WritingFundamentalsProps> = (props) => {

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
        <div className="iwgl-container">

            <h3 className="iwgl-instruction">
                {data.instruction ||
                    "Look at each uppercase letter and write its lowercase form."}
            </h3>

            <div className="iwgl-grid">

                {letters.map((letter, index) => {

                    const correct = isCorrect(index);

                    return (
                        <div className="iwgl-card" key={`${letter}-${index}`}>

                            <div className="iwgl-target">
                                {letter}
                            </div>

                            <input
                                className={`iwgl-input ${
                                    showAnswers
                                        ? correct
                                            ? "iwgl-input-correct"
                                            : "iwgl-input-wrong"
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
                                aria-label={`Lowercase letter for ${letter}`}
                            />

                            {showAnswers && (
                                <p className="iwgl-correct">
                                    Correct answer: {correctAnswers[index] ?? ""}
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

export default IdentifyWriteTheGivenLetter;
