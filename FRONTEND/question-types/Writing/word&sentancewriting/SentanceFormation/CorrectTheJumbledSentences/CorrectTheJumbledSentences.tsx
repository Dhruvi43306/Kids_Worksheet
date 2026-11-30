"use client";

import "@/styles/worksheet.css";

export default function CorrectTheJumbledSentences({
    data
}: {
    data: any
}) {
    const items = data?.items ?? [];

    return (
        <div className="ctjs-container">
            <h2 className="ctjs-title">Arrange the Words</h2>

            <p className="ctjs-instruction">
                Rearrange the words to make a correct sentence.
            </p>

            <div className="ctjs-list">
                {items.map((item: any, index: number) => (
                    <div className="ctjs-card" key={index}>
                        <div className="ctjs-number">
                            {index + 1}.
                        </div>

                        <div className="ctjs-words">
                            {item.jumbledWords.map(
                                (word: string, i: number) => (
                                    <span
                                        className="ctjs-word"
                                        key={i}
                                    >
                                        {word}
                                    </span>
                                )
                            )}
                        </div>

                        <div className="ctjs-lines">
                            {Array.from({
                                length: item.writingLines ?? 2
                            }).map((_, i) => (
                                <div
                                    className="ctjs-line"
                                    key={i}
                                />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}