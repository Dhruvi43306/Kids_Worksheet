"use client";

import "@/styles/worksheet.css";

export default function WriteSentencesUsingGivenWords({
    data
}: {
    data: any
}) {
    const items = data?.items ?? [];

    return (
        <div className="wsugw-container">
            <h2 className="wsugw-title">
                Write Sentences Using Given Words
            </h2>

            <p className="wsugw-instruction">
                Use the given words to write a meaningful sentence.
            </p>

            <div className="wsugw-list">
                {items.map((item: any, index: number) => (
                    <div className="wsugw-card" key={index}>
                        <div className="wsugw-number">
                            {index + 1}.
                        </div>

                        <div className="wsugw-word-list">
                            {item.givenWords.map(
                                (word: string, i: number) => (
                                    <span
                                        className="wsugw-word"
                                        key={i}
                                    >
                                        {word}
                                    </span>
                                )
                            )}
                        </div>

                        <div className="wsugw-lines">
                            {Array.from({
                                length: item.writingLines ?? 3
                            }).map((_, i) => (
                                <div
                                    className="wsugw-line"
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