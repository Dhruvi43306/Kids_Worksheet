"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface StateCapitalQuestion {
  state?: string;
  capital?: string;
  missingField?: string;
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
    state?: unknown;
    capital?: unknown;
    missingField?: unknown;
  };

  const questions: StateCapitalQuestion[] = Array.isArray(
    questionData.questions
  )
    ? (questionData.questions as StateCapitalQuestion[])
    : [
        {
          state: String(questionData.state || ""),
          capital: String(questionData.capital || ""),
          missingField: String(questionData.missingField || ""),
        },
      ];

  const answers = Array.isArray(userAnswer) ? userAnswer : [userAnswer];

  return (
    <div className="state-capital-complete-container">
      <p className="state-capital-complete-instruction">
        {String(
          questionData.instruction ||
            "Complete the missing state or capital."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = String(answers[index] || "");
        const correctAnswer = correctAnswers[index] || correctAnswers[0] || "";

        const missingField = String(item.missingField || "capital");

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="state-capital-complete-card" key={index}>
            <div className="state-capital-complete-header">
              <span className="state-capital-complete-number">
                Complete the information
              </span>
              <span className="state-capital-complete-icon">🇮🇳</span>
            </div>

            <div className="state-capital-complete-state">
              <span className="state-capital-complete-label">
                {missingField === "capital" ? "State" : "Capital"}
              </span>

              <h3>
                {missingField === "capital"
                  ? item.state
                  : item.capital}
              </h3>
            </div>

            <div className="state-capital-complete-sentence">
              <p>
                {missingField === "capital"
                  ? `${item.state} - ______`
                  : `${item.capital} is the capital of ______.`}
              </p>
            </div>

            <div className="state-capital-complete-answer-section">
              <label
                className="state-capital-complete-answer-label"
                htmlFor={`state-capital-answer-${index}`}
              >
                Write the missing{" "}
                {missingField === "capital" ? "capital city" : "state"}
              </label>

              <input
                id={`state-capital-answer-${index}`}
                type="text"
                value={selectedAnswer}
                placeholder={
                  missingField === "capital"
                    ? "Enter capital name..."
                    : "Enter state name..."
                }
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