
"use client";

import React, { useMemo, useState } from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

type Payload = {
    Question?: string;
    Word?: string;
    SyllableCount?: number;
    Options?: string[];
    Hint?: string;
    Explanation?: string;
};

const CountSyllables: React.FC<QuestionRendererProps> = ({
    question,
    showAnswers,
    onAnswerChange,
}) => {
    const payload = useMemo<Payload>(() => {
        try {
            return question.questionDataJson
                ? JSON.parse(question.questionDataJson)
                : {};
        } catch {
            return {};
        }
    }, [question.questionDataJson]);

    const [selected, setSelected] = useState("");

    const correctAnswer = String(question.correctAnswer ?? "");

    const options = useMemo(() => {
        const values = payload.Options?.length
            ? payload.Options
            : ["1", "2", "3", "4"];

        return Array.from(new Set([...values, correctAnswer]));
    }, [payload.Options, correctAnswer]);

    const handleSelect = (value: string) => {
        setSelected(value);
        onAnswerChange(value);
    };

    const isCorrect = selected.trim() === correctAnswer.trim();

    return (
        <div className="csy-question">
            {/* <div className="csy-heading">
                <span className="csy-icon">👏</span>
                <div>
                    <h3>Count the Syllables</h3>
                    <p>Clap for every beat you hear!</p>
                </div>
            </div> */}

            <div className="csy-card">
                <div className="csy-label">
                    Question {question.questionNumber}
                </div>

                <h4>{payload.Question || question.questionText}</h4>

                <div className="csy-word-area">
                    <span className="csy-word">{payload.Word}</span>
                    <div className="csy-clap">👏 👏 👏</div>
                    <p>Say the word aloud and count its beats.</p>
                </div>

                <div className="csy-options">
                    {options.map((option, index) => {
                        const isSelected = selected === option;
                        const isAnswer = showAnswers && option === correctAnswer;

                        return (
                            <button
                                key={`${option}-${index}`}
                                type="button"
                                className={[
                                    "csy-option",
                                    isSelected ? "csy-selected" : "",
                                    isAnswer ? "csy-correct" : "",
                                    showAnswers && isSelected && !isCorrect
                                        ? "csy-wrong"
                                        : "",
                                ].filter(Boolean).join(" ")}
                                onClick={() => handleSelect(option)}
                                disabled={showAnswers}
                            >
                                {option}
                                <span>{Number(option) === 1 ? " beat" : " beats"}</span>
                                {isAnswer && <b>✓</b>}
                            </button>
                        );
                    })}
                </div>

                {payload.Hint && !showAnswers && (
                    <div className="csy-hint">💡 {payload.Hint}</div>
                )}

                {showAnswers && (
                    <div className={`csy-feedback ${isCorrect ? "csy-good" : "csy-bad"}`}>
                        <strong>
                            {isCorrect ? "Wonderful counting! 🎉" : `Correct answer: ${correctAnswer}`}
                        </strong>
                        <p>{payload.Explanation}</p>
                    </div>
                )}
            </div>
        </div>
    );
};

export default CountSyllables;
