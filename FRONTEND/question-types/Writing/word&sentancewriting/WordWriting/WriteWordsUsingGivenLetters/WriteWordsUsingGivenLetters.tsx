"use client";

import "@/styles/worksheet.css";

export default function WriteWordsUsingGivenLetters({
    data
}: {
    data: any
}) {
    const items = data?.items ?? [];

    return (
        <div className="wwugl-container">
            <h2 className="wwugl-title">Write the Complete Word</h2>

            <p className="wwugl-instruction">
                Use the given letters to complete the word.
            </p>

            <div className="wwugl-grid">
                {items.map((item: any, index: number) => {
                    const givenLetters = item.givenLetters ?? [];

                    return (
                        <div className="wwugl-card" key={index}>
                            <div className="wwugl-number">
                                {index + 1}
                            </div>

                            <div className="wwugl-picture">
                                {item.picture}
                            </div>

                            <div className="wwugl-letter-grid">
                                {Array.from({
                                    length: item.letterCount
                                }).map((_, position) => {
                                    const given = givenLetters.find(
                                        (x: any) =>
                                            x.position === position
                                    );

                                    return (
                                        <span
                                            className={`wwugl-letter ${
                                                given
                                                    ? "wwugl-given"
                                                    : "wwugl-empty"
                                            }`}
                                            key={position}
                                        >
                                            {given?.letter ?? ""}
                                        </span>
                                    );
                                })}
                            </div>

                            <div className="wwugl-lines">
                                {Array.from({
                                    length: item.writingLines ?? 2
                                }).map((_, i) => (
                                    <div
                                        className="wwugl-line"
                                        key={i}
                                    />
                                ))}
                            </div>
                        </div>
                    );
                })}
            </div>
        </div>
    );
}