"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface WeatherActivityQuestion {
  weatherCondition: string;
  dailyActivity: string;
  situation: string;
  options: string[];
}

export default function RelationshipBetweenWeatherDailyActivities({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
   const questions: WeatherActivityQuestion[] =
    "questions" in data && Array.isArray(data.questions)
      ? (data.questions as WeatherActivityQuestion[])
      : [];


  const answers = Array.isArray(userAnswer) ? userAnswer : [];

  return (
    <div className="weather-activity-container">
      <p className="weather-activity-instruction">
        {String(
           (data as typeof data & { instruction?: unknown }).instruction ||
            "Read each situation and choose how the weather affects the activity."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = answers[index] || "";
        const correctAnswer = correctAnswers[index] || "";
        const isCorrect = selectedAnswer === correctAnswer;

        return (
          <div className="weather-activity-card" key={index}>
            <div className="weather-activity-header">
              <span className="weather-activity-number">
                Question {index + 1}
              </span>

              <span className="weather-activity-weather">
                {item.weatherCondition}
              </span>
            </div>

            <div className="weather-activity-details">
              <div>
                <span className="weather-activity-label">Daily activity</span>
                <strong>{item.dailyActivity}</strong>
              </div>
            </div>

            <p className="weather-activity-situation">{item.situation}</p>

            <div className="weather-activity-options">
              {item.options.map((option, optionIndex) => {
                const selected = selectedAnswer === option;
                const correct = showAnswers && option === correctAnswer;

                return (
                  <button
                    type="button"
                    key={optionIndex}
                    disabled={showAnswers}
                    className={`weather-activity-option ${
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
                  >
                    <span className="weather-activity-option-letter">
                      {String.fromCharCode(65 + optionIndex)}
                    </span>

                    <span>{option}</span>

                    {correct && (
                      <span className="weather-activity-mark">✓</span>
                    )}

                    {showAnswers && selected && !isCorrect && (
                      <span className="weather-activity-mark">✗</span>
                    )}
                  </button>
                );
              })}
            </div>

            {showAnswers && (
              <p
                className={`weather-activity-feedback ${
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