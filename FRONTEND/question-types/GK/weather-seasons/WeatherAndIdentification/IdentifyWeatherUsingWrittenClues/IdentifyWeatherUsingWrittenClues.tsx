"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface WeatherQuestion {
  clues: string[];
}

export default function IdentifyWeatherUsingWrittenClues({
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

  const questions: WeatherQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as WeatherQuestion[])
      : [];

  const answers = Array.isArray(userAnswer) ? userAnswer : [];

  return (
    <div className="weather-clue-container">
      <p className="weather-clue-instruction">
        {String(
          questionData.instruction ||
            "Read all three clues and identify the weather condition."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = answers[index] || "";
        const correctAnswer = correctAnswers[index] || "";
        const isCorrect =
          selectedAnswer.toLowerCase() === correctAnswer.toLowerCase();

        return (
          <div className="weather-clue-card" key={index}>
            <div className="weather-clue-header">
              <span className="weather-clue-number">
                Question {index + 1}
              </span>

              <span className="weather-clue-icon">🌤️</span>
            </div>

            <h4 className="weather-clue-title">
              What is the weather?
            </h4>

            <div className="weather-clue-list">
              {Array.isArray(item.clues) &&
                item.clues.map((clue, clueIndex) => (
                  <div className="weather-clue-item" key={clueIndex}>
                    <span className="weather-clue-bullet">
                      {clueIndex + 1}
                    </span>

                    <p>{clue}</p>
                  </div>
                ))}
            </div>

            <div className="weather-clue-answer-section">
              <label className="weather-clue-label">
                Your Answer
              </label>

              <input
                type="text"
                className={`weather-clue-input ${
                  showAnswers
                    ? isCorrect
                      ? "weather-clue-correct"
                      : "weather-clue-incorrect"
                    : ""
                }`}
                placeholder="Write the weather condition..."
                value={selectedAnswer}
                disabled={showAnswers}
                onChange={(event) => {
                  const updatedAnswers = [...answers];
                  updatedAnswers[index] = event.target.value;
                  onAnswerChange(updatedAnswers);
                }}
              />
            </div>

            {showAnswers && (
              <div
                className={`weather-clue-feedback ${
                  isCorrect ? "weather-clue-feedback-right" : "weather-clue-feedback-wrong"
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