
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface WeatherSituationQuestion {
  weatherCondition?: string;
  situation?: string;
  question?: string;
  options?: string[];
}

export default function SolveWeatherBasedSituationalQuestions({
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
    situation?: unknown;
    question?: unknown;
    options?: unknown;
  };

  const isArrayFormat = Array.isArray(questionData.questions);

  const questions: WeatherSituationQuestion[] = isArrayFormat
    ? questionData.questions as WeatherSituationQuestion[]
    : [
        {
          weatherCondition: String(questionData.weatherCondition || ""),
          situation: String(questionData.situation || ""),
          question: String(questionData.question || ""),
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
    <div className="weather-solve-container">
      <p className="weather-solve-instruction">
        {String(
          questionData.instruction ||
            "Read each weather situation and choose the safest and best solution."
        )}
      </p>

      {questions.map((item, index) => {
        const selectedAnswer = answers[index] || "";
        const correctAnswer = correctAnswers[index] || "";

        const isCorrect =
          selectedAnswer.trim().toLowerCase() ===
          correctAnswer.trim().toLowerCase();

        return (
          <div className="weather-solve-card" key={index}>
            <div className="weather-solve-header">
              <span className="weather-solve-number">
                Question {index + 1}
              </span>

              {item.weatherCondition && (
                <span className="weather-solve-condition">
                  {item.weatherCondition}
                </span>
              )}
            </div>

            {item.situation && (
              <div className="weather-solve-situation">
                <span className="weather-solve-label">
                  Situation
                </span>
                <p>{item.situation}</p>
              </div>
            )}

            {item.question && (
              <h4 className="weather-solve-question">
                {item.question}
              </h4>
            )}

            <div className="weather-solve-options">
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
                      className={`weather-solve-option ${optionClass}`}
                      onClick={() => handleAnswer(index, option)}
                    >
                      <span className="weather-solve-option-letter">
                        {String.fromCharCode(65 + optionIndex)}
                      </span>

                      <span>{option}</span>

                      {showAnswers && correct && (
                        <span className="weather-solve-mark">✓</span>
                      )}

                      {showAnswers && selected && !correct && (
                        <span className="weather-solve-mark">✗</span>
                      )}
                    </button>
                  );
                }
              )}
            </div>

            {showAnswers && (
              <p
                className={`weather-solve-feedback ${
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
