
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface FestivalClueQuestion {
  clues?: string[];
}

export default function IdentifyFestivalsUsingCulturalClues({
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

  const questions: FestivalClueQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as FestivalClueQuestion[])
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

  return (
    <div className="festival-clue-container">
      <p className="festival-clue-instruction">
        {String(
          questionData.instruction ||
            "Read all three cultural clues and identify the festival."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = String(answers[index] || "");

        const correctAnswer =
          correctAnswers[index] || correctAnswers[0] || "";

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="festival-clue-card" key={index}>
            <div className="festival-clue-header">
              <span className="festival-clue-number">
                Question {index + 1}
              </span>

              <span className="festival-clue-icon">🎉</span>
            </div>

            <div className="festival-clue-list">
              <h4>Read the cultural clues</h4>

              {Array.isArray(item.clues) &&
                item.clues.map((clue, clueIndex) => (
                  <div className="festival-clue-item" key={clueIndex}>
                    <span className="festival-clue-bullet">
                      {clueIndex + 1}
                    </span>

                    <p>{String(clue)}</p>
                  </div>
                ))}
            </div>

            <div className="festival-clue-answer-section">
              <label className="festival-clue-label">
                Which festival is described?
              </label>

              <input
                type="text"
                value={selectedAnswer}
                placeholder="Enter the festival name..."
                disabled={showAnswers}
                className={`festival-clue-input ${
                  showAnswers
                    ? isCorrect
                      ? "festival-clue-correct"
                      : "festival-clue-incorrect"
                    : ""
                }`}
                onChange={(event) => {
                  const updatedAnswers = [...answers];
                  updatedAnswers[index] = event.target.value;
                  onAnswerChange(updatedAnswers);
                }}
              />
            </div>

            {showAnswers && (
              <div
                className={`festival-clue-feedback ${
                  isCorrect
                    ? "festival-clue-feedback-right"
                    : "festival-clue-feedback-wrong"
                }`}
              >
                {isCorrect
                  ? "✓ Correct! Well done!"
                  : `Correct answer: ${correctAnswer}`}
              </div>
            )}
          </div>
        );
      })}
    </div>
  );
}
