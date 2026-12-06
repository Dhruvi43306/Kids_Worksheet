"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface WeatherDescriptionQuestion {
  sentence: string;
  hint: string;
  missingWord: string;
}

export default function CompleteMissingWeatherDescriptions({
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

  const questions: WeatherDescriptionQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as WeatherDescriptionQuestion[])
      : [];

  const answers = Array.isArray(userAnswer) ? userAnswer : [];

  return (
    <div className="weather-missing-container">
      <p className="weather-missing-instruction">
        {String(
          questionData.instruction ||
            "Read each sentence and complete it with the correct weather word."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = String(answers[index] || "");
        const correctAnswer = correctAnswers[index] || "";

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="weather-missing-card" key={index}>
            <div className="weather-missing-header">
              <span className="weather-missing-number">
                Question {index + 1}
              </span>

              <span className="weather-missing-icon">🌦️</span>
            </div>

            <div className="weather-missing-sentence">
              <p>{item.sentence}</p>
            </div>

            <div className="weather-missing-hint">
              <span className="weather-missing-hint-label">
                💡 Hint
              </span>
              <p>{item.hint}</p>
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
                onChange={(event) => {
                  const updatedAnswers = [...answers];
                  updatedAnswers[index] = event.target.value;
                  onAnswerChange(updatedAnswers);
                }}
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
                  : `Correct answer: ${correctAnswer}`}
              </div>
            )}
          </div>
        );
      })}
    </div>
  );
}