
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

export default function CompleteMissingWeatherDescriptions({
  question,
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
  };

  const sentence = String(question.questionText || "");
  const selectedAnswer = String(userAnswer || "");
  const correctAnswer = correctAnswers[0] || "";

  const isCorrect =
    selectedAnswer.trim().toLowerCase() ===
    correctAnswer.trim().toLowerCase();

  return (
    <div className="weather-missing-container">
      <p className="weather-missing-instruction">
        {String(
          questionData.instruction ||
            "Read the sentence and complete it with the correct weather word."
        )}
      </p>

      <div className="weather-missing-card">
        <div className="weather-missing-header">
          <span className="weather-missing-number">
            Complete the sentence
          </span>

          <span className="weather-missing-icon">🌦️</span>
        </div>

        <div className="weather-missing-sentence">
          <p>{sentence}</p>
        </div>

        <div className="weather-missing-answer-section">
          <label className="weather-missing-label">
            Missing weather word
          </label>

          <input
            type="text"
            value={selectedAnswer}
            placeholder="Type your answer..."
            disabled={showAnswers}
            className={`weather-missing-input ${
              showAnswers
                ? isCorrect
                  ? "weather-missing-correct"
                  : "weather-missing-incorrect"
                : ""
            }`}
            onChange={(event) =>
              onAnswerChange(event.target.value)
            }
          />
        </div>

        {showAnswers && (
          <div
            className={`weather-missing-feedback ${
              isCorrect
                ? "weather-missing-feedback-right"
                : "weather-missing-feedback-wrong"
            }`}
          >
            {isCorrect
              ? "✓ Correct! Well done."
              : `Correct answer: ${correctAnswer || "Not available"}`}
          </div>
        )}
      </div>
    </div>
  );
}
