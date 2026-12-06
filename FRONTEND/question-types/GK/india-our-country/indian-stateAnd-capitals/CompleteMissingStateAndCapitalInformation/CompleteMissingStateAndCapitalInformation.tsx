"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface StateCapitalQuestion {
  state: string;
  sentence: string;
  hint: string;
}

export default function CompleteMissingStateAndCapitalInformation({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
  };

  const questions: StateCapitalQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as StateCapitalQuestion[])
      : [];

  const answers = Array.isArray(userAnswer) ? userAnswer : [];

  return (
    <div className="state-capital-complete-container">
      <p className="state-capital-complete-instruction">
        {String(
          questionData.instruction ||
            "Complete each sentence by writing the correct capital city."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = String(answers[index] || "");
        const correctAnswer = correctAnswers[index] || "";

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="state-capital-complete-card" key={index}>
            <div className="state-capital-complete-header">
              <span className="state-capital-complete-number">
                Question {index + 1}
              </span>

              <span className="state-capital-complete-icon">🇮🇳</span>
            </div>

            <div className="state-capital-complete-state">
              <span className="state-capital-complete-label">
                Indian State
              </span>
              <h3>{item.state}</h3>
            </div>

            <div className="state-capital-complete-sentence">
              <p>
                {item.sentence || `The capital of ${item.state} is ______.`}
              </p>
            </div>

            <div className="state-capital-complete-hint">
              <span>💡 Hint</span>
              <p>{item.hint}</p>
            </div>

            <div className="state-capital-complete-answer-section">
              <label
                className="state-capital-complete-answer-label"
                htmlFor={`state-capital-answer-${index}`}
              >
                Write the capital city
              </label>

              <input
                id={`state-capital-answer-${index}`}
                type="text"
                value={selectedAnswer}
                placeholder="Enter capital name..."
                disabled={showAnswers}
                className={`state-capital-complete-input ${
                  showAnswers
                    ? isCorrect
                      ? "state-capital-complete-correct"
                      : "state-capital-complete-incorrect"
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
                className={`state-capital-complete-feedback ${
                  isCorrect
                    ? "state-capital-complete-feedback-right"
                    : "state-capital-complete-feedback-wrong"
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