"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface WeatherQuestion {
  weatherCondition: string;
  situation: string;
  options: string[];
}

export default function PredictEffectsDifferentWeatherConditions({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questions: WeatherQuestion[] =
    "questions" in data && Array.isArray(data.questions)
      ? (data.questions as WeatherQuestion[])
      : [];


  const answers = Array.isArray(userAnswer) ? userAnswer : [];

  return (
    <div className="weather-effect-container">
      <p className="weather-effect-instruction">
        {String(
           (data as typeof data & { instruction?: unknown }).instruction  ||
            "Read each weather condition and predict its likely effect."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = answers[index] || "";
        const correctAnswer = correctAnswers[index] || "";

        const isCorrect = selectedAnswer === correctAnswer;

        return (
          <div className="weather-effect-card" key={index}>
            <div className="weather-effect-header">
              <span className="weather-effect-number">
                Question {index + 1}
              </span>

              <span className="weather-effect-condition">
                {item.weatherCondition}
              </span>
            </div>

            <p className="weather-effect-situation">
              {item.situation}
            </p>

            <div className="weather-effect-options">
              {item.options.map((option, optionIndex) => {
                const selected = selectedAnswer === option;
                const correct = showAnswers && option === correctAnswer;

                return (
                  <button
                    type="button"
                    key={optionIndex}
                    className={`weather-effect-option ${
                      selected ? "selected" : ""
                    } ${correct ? "correct" : ""} ${
                      showAnswers && selected && !isCorrect
                        ? "incorrect"
                        : ""
                    }`}
                    onClick={() => {
                      if (showAnswers) return;

                      const updatedAnswers = [...answers];
                      updatedAnswers[index] = option;
                      onAnswerChange(updatedAnswers);
                    }}
                    disabled={showAnswers}
                  >
                    <span className="weather-effect-option-letter">
                      {String.fromCharCode(65 + optionIndex)}
                    </span>

                    <span>{option}</span>

                    {correct && <span className="weather-effect-mark">✓</span>}
                    {showAnswers && selected && !isCorrect && (
                      <span className="weather-effect-mark">✗</span>
                    )}
                  </button>
                );
              })}
            </div>

            {showAnswers && (
              <p
                className={`weather-effect-feedback ${
                  isCorrect ? "right" : "wrong"
                }`}
              >
                {isCorrect
                  ? "Correct! Well done."
                  : `Correct answer: ${correctAnswer}`}
              </p>
            )}
          </div>
        );
      })}
    </div>
  );
}