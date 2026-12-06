
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface NationalSymbolQuestion {
  clues?: string[];
}

export default function IdentifyNationalSymbolsUsingWrittenClues({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
    clues?: unknown;
  };

  const questions: NationalSymbolQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as NationalSymbolQuestion[])
      : [
          {
            clues: Array.isArray(questionData.clues)
              ? (questionData.clues as string[])
              : [],
          },
        ];

  const answers: string[] = Array.isArray(userAnswer)
    ? userAnswer
    : [];

  const handleAnswerChange = (index: number, value: string) => {
    const updatedAnswers = [...answers];
    updatedAnswers[index] = value;
    onAnswerChange(updatedAnswers);
  };

  return (
    <div className="national-symbol-clue-container">
      <p className="national-symbol-clue-instruction">
        {String(
          questionData.instruction ||
            "Read the clues and write the name of the correct national symbol of India."
        )}
      </p>

      <div className="national-symbol-clue-list">
        {questions.map((item, index) => {
          const correctAnswer =
            correctAnswers[index] || correctAnswers[0] || "";

          const userValue = answers[index] || "";

          const isCorrect =
            userValue.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div
              className="national-symbol-clue-card"
              key={index}
            >
              <h3 className="national-symbol-clue-number">
                Question {index + 1}
              </h3>

              <div className="national-symbol-clue-box">
                {Array.isArray(item.clues) &&
                  item.clues.map((clue, clueIndex) => (
                    <p
                      className="national-symbol-clue-text"
                      key={clueIndex}
                    >
                      <span>{clueIndex + 1}.</span> {clue}
                    </p>
                  ))}
              </div>

              <label className="national-symbol-clue-label">
                Your Answer:
              </label>

              <input
                type="text"
                className="national-symbol-clue-input"
                placeholder="Enter national symbol name"
                value={userValue}
                disabled={showAnswers}
                onChange={(e) =>
                  handleAnswerChange(index, e.target.value)
                }
              />

              {showAnswers && (
                <div
                  className={`national-symbol-clue-feedback ${
                    isCorrect ? "correct" : "incorrect"
                  }`}
                >
                  <span>
                    {isCorrect ? "Correct!" : "Correct Answer:"}
                  </span>

                  {!isCorrect && (
                    <strong>{correctAnswer}</strong>
                  )}
                </div>
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
