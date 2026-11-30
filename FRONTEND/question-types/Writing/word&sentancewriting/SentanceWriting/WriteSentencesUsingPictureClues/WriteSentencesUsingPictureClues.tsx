"use client";

import "@/styles/worksheet.css"

export default function WriteSentencesUsingPictureClues({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="wspc-container">
            <h2 className="wspc-title">
                Write Sentences Using Picture Clues
            </h2>

            <p className="wspc-instruction">
                Use the clues to write a meaningful sentence.
            </p>

            <div className="wspc-grid">
                {items.map((item: any, index: number) => (
                    <div className="wspc-card" key={index}>
                        <div className="wspc-number">
                            {index + 1}.
                        </div>

                        <div className="wspc-picture">
                            {item.picture}
                        </div>

                        <div className="wspc-clues">
                            {(item.clues ?? []).map(
                                (clue: string, i: number) => (
                                    <span
                                        className="wspc-clue"
                                        key={i}
                                    >
                                        {clue}
                                    </span>
                                )
                            )}
                        </div>

                        <div className="wspc-lines">
                            {Array.from({
                                length: item.writingLines ?? 2
                            }).map((_, i) => (
                                <div
                                    className="wspc-line"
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