
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface WeatherActivityQuestion {
  weatherCondition?: string;
  dailyActivity?: string;
  situation?: string;
  options?: string[];
}

export default function RelationshipBetweenWeatherDailyActivities({
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    questions?: unknown;
    weatherCondition?: unknown;
    dailyActivity?: unknown;
    situation?: unknown;
    options?: unknown;
  };

  const isArrayFormat = Array.isArray(questionData.questions);

  const questions: WeatherActivityQuestion[] = isArrayFormat
    ? questionData.questions as WeatherActivityQuestion[]
    : [
        {
          weatherCondition: String(questionData.weatherCondition || ""),
          dailyActivity: String(questionData.dailyActivity || ""),
          situation: String(questionData.situation || ""),
          options: Array.isArray(questionData.options)
            ? questionData.options.map(String)
            : [],
        },
      ];

  const answers: string[] = Array.isArray(userAnswer)
    ? userAnswer
    : typeof userAnswer === "string"
      ? [userAnswer]
      : [];

  const handleAnswer = (index: number, value: string) => {
    if (!isArrayFormat) {
      onAnswerChange(value);
      return;
    }

    const updatedAnswers = [...answers];
    updatedAnswers[index] = value;
    onAnswerChange(updatedAnswers);
  };

  return (
    <div className="weather-activity-container">
      <p className="weather-activity-instruction">
        {String(
          questionData.instruction ||
            "Read each situation and choose how the weather affects the activity."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = answers[index] || "";
        const correctAnswer = correctAnswers[index] || "";

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="weather-activity-card" key={index}>
            <div className="weather-activity-header">
              <span className="weather-activity-number">
                Question {index + 1}
              </span>

              {item.weatherCondition && (
                <span className="weather-activity-weather">
                  {item.weatherCondition}
                </span>
              )}
            </div>

            {item.dailyActivity && (
              <div className="weather-activity-details">
                <div>
                  <span className="weather-activity-label">
                    Daily activity
                  </span>
                  <strong>{item.dailyActivity}</strong>
                </div>
              </div>
            )}

            {item.situation && (
              <p className="weather-activity-situation">
                {item.situation}
              </p>
            )}

            <div className="weather-activity-options">
              {(Array.isArray(item.options) ? item.options : []).map(
                (option, optionIndex) => {
                  const selected = selectedAnswer === option;
                  const correct =
                    option.trim().toLowerCase() ===
                    correctAnswer.trim().toLowerCase();

                  let optionClass = "";

                  if (showAnswers && correct) {
                    optionClass = "correct";
                  } else if (showAnswers && selected && !correct) {
                    optionClass = "incorrect";
                  } else if (selected) {
                    optionClass = "selected";
                  }

                  return (
                    <button
                      type="button"
                      key={optionIndex}
                      disabled={showAnswers}
                      className={`weather-activity-option ${optionClass}`}
                      onClick={() => handleAnswer(index, option)}
                    >
                      <span className="weather-activity-option-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>

                      <span>{option}</span>

                      {showAnswers && correct && (
                        <span className="weather-activity-mark">✓</span>
                      )}

                      {showAnswers && selected && !correct && (
                        <span className="weather-activity-mark">✗</span>
                      )}
                    </button>
                  );
                }
              )}
            </div>

            {showAnswers && (
              <p
                className={`weather-activity-feedback ${
                  isCorrect ? "right" : "wrong"
                }`}
              >
                {isCorrect
                  ? "Correct! Well done."
                  : `Correct answer: ${correctAnswer || "Not available"}`}
              </p>
            )}
          </div>
        );
      })}
    </div>
  );
}
