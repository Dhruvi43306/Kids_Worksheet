
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface NationalSymbolMissingQuestion {
  wordWithMissingLetters?: string;
  hint?: string;
  missingLetterCount?: number;
}

export default function CompleteMissingNationalSymbolNames({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
    wordWithMissingLetters?: unknown;
    hint?: unknown;
    missingLetterCount?: unknown;
  };

  const questions: NationalSymbolMissingQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as NationalSymbolMissingQuestion[])
      : [
          {
            wordWithMissingLetters: String(
              questionData.wordWithMissingLetters || ""
            ),
            hint: String(questionData.hint || ""),
            missingLetterCount: Number(
              questionData.missingLetterCount || 0
            ),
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
    <div className="national-symbol-missing-container">
      <p className="national-symbol-missing-instruction">
        {String(
          questionData.instruction ||
            "Complete the missing letters to identify each national symbol of India."
        )}
      </p>

      <div className="national-symbol-missing-list">
        {questions.map((item, index) => {
          const correctAnswer =
            correctAnswers[index] || correctAnswers[0] || "";

          const userValue = answers[index] || "";

          const isCorrect =
            userValue.trim().toLowerCase() ===
            correctAnswer.trim().toLowerCase();

          return (
            <div
              className="national-symbol-missing-card"
              key={index}
            >
              <h3 className="national-symbol-missing-number">
                Question {index + 1}
              </h3>

              <div className="national-symbol-missing-word">
                {item.wordWithMissingLetters}
              </div>

              {item.hint && (
                <p className="national-symbol-missing-hint">
                  <strong>Hint:</strong> {item.hint}
                </p>
              )}

              <p className="national-symbol-missing-count">
                Missing letters: {item.missingLetterCount}
              </p>

              <input
                type="text"
                className="national-symbol-missing-input"
                placeholder="Write the complete name"
                value={userValue}
                disabled={showAnswers}
                onChange={(e) =>
                  handleAnswerChange(index, e.target.value)
                }
              />

              {showAnswers && (
                <div
                  className={`national-symbol-missing-feedback ${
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
