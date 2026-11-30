
"use client";

import React, { useEffect, useState } from "react";
import "@/styles/worksheet.css";

import {
    WritingFundamentalsProps,
    parseWritingAnswer,
    getWritingCorrectAnswers
} from "@/app/components/Worksheet/Writing/WritingFundamentalsQuestionHelpers";

import { AnswerBox, answerMatches } from "@/renderer/questionHelpers";

interface CopyWord {
    word: string;
    icon: string;
    visualType?: string;
}

const CopyTheGivenWords: React.FC<WritingFundamentalsProps> = (props) => {
    const { data, userAnswer, showAnswers, onAnswerChange } = props;
const words: CopyWord[] = (data.words ?? []).map((item: any) => ({
    word: item.word ?? item.Word ?? "",
    icon: item.icon ?? item.Icon ?? "",
    visualType: item.visualType ?? item.VisualType ?? "database"
}));
console.log("COPY WORDS DATA:", data.words);
console.log("NORMALIZED WORDS:", words);
    const [answers, setAnswers] = useState<string[]>([]);

    useEffect(() => {
        setAnswers(parseWritingAnswer(userAnswer));
    }, [userAnswer, props.question?.questionNumber]);

    const correctAnswers = getWritingCorrectAnswers(props);

    const handleChange = (index: number, value: string) => {
        if (showAnswers) return;

        const updated = [...answers];
        updated[index] = value;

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
        <div className="cgw-container">
            <div className="cgw-header">
                <h3>
                    {data.instruction || "Copy the given words."}
                </h3>
                {/* <p>Look carefully and write each word.</p> */}
            </div>

            <div className="cgw-list">
                {words.map((item, index) => {
                    const correct = isCorrect(index);

                    return (
                        <div className="cgw-card" key={`${item.word}-${index}`}>

                            <div className="cgw-picture">
                                {item.icon || "📝"}
                            </div>

                            <div className="cgw-reference">
                                {/* <span>Copy this word</span> */}

                                <strong>
                                    {item.word || "Word not available"}
                                </strong>
                            </div>

                            <div className="cgw-writing-area">
                                <input
                                    type="text"
                                    value={answers[index] ?? ""}
                                    onChange={(e) =>
                                        handleChange(index, e.target.value)
                                    }
                                    placeholder="Write the word here"
                                    disabled={showAnswers}
                                    className={`cgw-input ${
                                        showAnswers
                                            ? correct
                                                ? "cgw-input-correct"
                                                : "cgw-input-wrong"
                                            : ""
                                    }`}
                                />
                            </div>

                            {showAnswers && (
                                <div className="cgw-correct">
                                    Correct word: {correctAnswers[index] ?? item.word}
                                </div>
                            )}
                        </div>
                    );
                })}
            </div>

            {showAnswers && (
                <AnswerBox answer={correctAnswers.join(", ")} />
            )}
        </div>
    );
};

export default CopyTheGivenWords;
