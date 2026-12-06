"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface WeatherRiddleQuestion {
  riddle: string;
  hint: string;
}

export default function SolveWeatherBasedRiddles({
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

  const questions: WeatherRiddleQuestion[] =
    Array.isArray(questionData.questions)
      ? (questionData.questions as WeatherRiddleQuestion[])
      : [];

  const answers = Array.isArray(userAnswer) ? userAnswer : [];

  return (
    <div className="weather-riddle-container">
      <p className="weather-riddle-instruction">
        {String(
          questionData.instruction ||
            "Read each riddle and guess the correct weather condition."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = String(answers[index] || "");
        const correctAnswer = correctAnswers[index] || "";

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="weather-riddle-card" key={index}>
            <div className="weather-riddle-header">
              <span className="weather-riddle-number">
                Question {index + 1}
              </span>

              <span className="weather-riddle-icon">🌈</span>
            </div>

            <div className="weather-riddle-content">
              <span className="weather-riddle-label">
                Weather Riddle
              </span>

              <p>{item.riddle}</p>
            </div>

            <div className="weather-riddle-hint">
              <span className="weather-riddle-hint-label">
                💡 Hint
              </span>

              <p>{item.hint}</p>
            </div>

            <div className="weather-riddle-answer-section">
              <label className="weather-riddle-answer-label">
                Guess the weather
              </label>

              <input
                type="text"
                value={selectedAnswer}
                placeholder="Write your answer..."
                disabled={showAnswers}
                className={`weather-riddle-input ${
                  showAnswers
                    ? isCorrect
                      ? "weather-riddle-correct"
                      : "weather-riddle-incorrect"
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
                className={`weather-riddle-feedback ${
                  isCorrect
                    ? "weather-riddle-feedback-right"
                    : "weather-riddle-feedback-wrong"
                }`}
              >
                {isCorrect
                  ? "✓ Correct! Great guessing."
                  : `Correct answer: ${correctAnswer}`}
              </div>
            )}
          </div>
        );
      })}
    </div>
  );
}