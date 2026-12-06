
"use client";

import React from "react";
import type { QuestionRendererProps } from "@/renderer/QuestionRendererTypes";
import "@/styles/worksheet.css";

interface WeatherPair {
  left: string;
  right: string;
}

export default function PredictEffectsDifferentWeatherConditions({
  question,
  data,
  showAnswers,
  userAnswer,
  onAnswerChange,
  correctAnswers,
}: QuestionRendererProps) {
  const questionData = data as typeof data & {
    instruction?: unknown;
    answerType?: unknown;
    weatherCondition?: unknown;
    pictureHint?: unknown;
    options?: unknown;
    choices?: unknown;
    statement?: unknown;
    sentence?: unknown;
    question?: unknown;
    acceptedAnswers?: unknown;
    pairs?: unknown;
  };

  const answerType = String(
    questionData.answerType || "single_choice"
  ).toLowerCase();

const correctAnswer =
  correctAnswers?.[0] || String(question.correctAnswer || "");

  const options: string[] = Array.isArray(questionData.options)
    ? questionData.options.map(String)
    : Array.isArray(questionData.choices)
      ? questionData.choices.map(String)
      : answerType === "true_false"
        ? ["True", "False"]
        : answerType === "yes_no"
          ? ["Yes", "No"]
          : [];

  const pairs: WeatherPair[] = Array.isArray(questionData.pairs)
    ? questionData.pairs.flatMap((pair: unknown): WeatherPair[] => {
        if (typeof pair !== "object" || pair === null) {
          return [];
        }

        const values = pair as Record<string, unknown>;
        const left = values.left ?? values.number;
        const right = values.right ?? values.answer;

        return left == null || right == null
          ? []
          : [{ left: String(left), right: String(right) }];
      })
    : [];

  const acceptedAnswers: string[] = Array.isArray(
    questionData.acceptedAnswers
  )
    ? questionData.acceptedAnswers.map(String)
    : [correctAnswer];

  const selectedAnswer =
    typeof userAnswer === "string" ? userAnswer : "";

  const matchingAnswers: Record<number, string> =
    userAnswer &&
    typeof userAnswer === "object" &&
    !Array.isArray(userAnswer)
      ? userAnswer as Record<number, string>
      : {};

  const normalize = (value: string) =>
    value.trim().toLowerCase();

  const isTextCorrect = acceptedAnswers.some(
    (answer) => normalize(answer) === normalize(selectedAnswer)
  );

  const expectedPairs = correctAnswer
    .split(";")
    .map((item) => item.trim())
    .filter(Boolean);

  const isMatchingCorrect =
  pairs.length > 0 &&
  pairs.length === expectedPairs.length &&
  pairs.every((pair, index) => {
    const expected = expectedPairs[index] || "";
    const expectedRight = expected.includes(" - ")
      ? expected.split(" - ").slice(1).join(" - ").trim()
      : "";

    return (
      normalize(matchingAnswers[index] || "") ===
      normalize(expectedRight)
    );
  });

  const handleMatchingAnswer = (index: number, value: string) => {
    onAnswerChange({
      ...matchingAnswers,
      [index]: value,
    });
  };

  const questionText = String(question.questionText || "");

  const displayText = String(
    questionData.statement ||
      questionData.sentence ||
      questionData.question ||
      questionText
  );

  const isMatching = answerType === "matching";
  const isFillBlank = answerType === "fill_in_the_blank";

  const isCorrect = isMatching
    ? isMatchingCorrect
    : isTextCorrect;

  return (
    <div className="weather-effect-container">
      <p className="weather-effect-instruction">
        {String(
          questionData.instruction ||
            "Read the weather condition and answer the question."
        )}
      </p>

      <div className="weather-effect-card">
        <div className="weather-effect-header">
          <span className="weather-effect-number">
            Weather Question
          </span>

          {questionData.weatherCondition != null && (
            <span className="weather-effect-condition">
              {String(questionData.weatherCondition)}
            </span>
          )}
        </div>

        {questionData.pictureHint != null && (
          <p className="weather-effect-situation">
            💡 {String(questionData.pictureHint)}
          </p>
        )}

        <p className="weather-effect-situation">
          {displayText}
        </p>

        {/* SINGLE CHOICE, TRUE/FALSE AND YES/NO */}
        {!isMatching && !isFillBlank && (
          <div className="weather-effect-options">
            {options.map((option, index) => {
              const selected = selectedAnswer === option;
              const correct =
                normalize(option) === normalize(correctAnswer);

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
                  key={index}
                  className={`weather-effect-option ${optionClass}`}
                  disabled={showAnswers}
                  onClick={() => onAnswerChange(option)}
                >
                  <span className="weather-effect-option-letter">
                    {String.fromCharCode(65 + index)}
                  </span>

                  <span>{option}</span>

                  {showAnswers && correct && <span>✓</span>}
                  {showAnswers && selected && !correct && (
                    <span>✗</span>
                  )}
                </button>
              );
            })}
          </div>
        )}

        {/* FILL IN THE BLANK */}
        {isFillBlank && (
          <div className="weather-effect-answer-section">
            <input
              type="text"
              className="weather-effect-input"
              placeholder="Type your answer..."
              value={selectedAnswer}
              disabled={showAnswers}
              onChange={(event) =>
                onAnswerChange(event.target.value)
              }
            />
          </div>
        )}

        {/* MATCHING */}
        {isMatching && (
          <div className="weather-effect-options">
            {pairs.map((pair, index) => {
              const selected = matchingAnswers[index] || "";

              const expected = expectedPairs[index] || "";
              const expectedRight = expected.includes(" - ")
                ? expected.split(" - ").slice(1).join(" - ").trim()
                : "";

              const pairCorrect =
                normalize(selected) === normalize(expectedRight);

              return (
                <div
                  className="weather-effect-match-row"
                  key={index}
                >
                  <p>{pair.left}</p>

                  <select
                    value={selected}
                    disabled={showAnswers}
                    onChange={(event) =>
                      handleMatchingAnswer(index, event.target.value)
                    }
                  >
                    <option value="">Choose the effect</option>

                    {pairs.map((item, optionIndex) => (
                      <option
                        key={optionIndex}
                        value={item.right}
                      >
                        {item.right}
                      </option>
                    ))}
                  </select>

                  {showAnswers && (
                    <span>
                      {pairCorrect ? "✓" : `Correct: ${expectedRight}`}
                    </span>
                  )}
                </div>
              );
            })}
          </div>
        )}

        {showAnswers && (
          <div
            className={`weather-effect-feedback ${
              isCorrect ? "right" : "wrong"
            }`}
          >
            {isCorrect
              ? "Correct! Well done."
              : isMatching
                ? `Correct answers: ${correctAnswer || "Not available"}`
                : `Correct answer: ${correctAnswer || "Not available"}`}
          </div>
        )}
      </div>
    </div>
  );
}
