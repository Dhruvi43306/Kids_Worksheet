"use client";

import "@/styles/worksheet.css";

export default function WriteStoryUsingPictureClues({
    data
}: {
    data: any;
}) {
    const items = data?.items ?? [];

    return (
        <div className="wsupc-container">
            <h2 className="wsupc-title">Write a Story Using Clues</h2>

            <p className="wsupc-instruction">
                Use the clues to create your own interesting story.
            </p>

            <div className="wsupc-grid">
                {items.map((item: any, index: number) => (
                    <div className="wsupc-card" key={index}>
                        <div className="wsupc-number">
                            {index + 1}.
                        </div>

                        {item.storyTitleHint && (
                            <div className="wsupc-title-hint">
                                Story idea: {item.storyTitleHint}
                            </div>
                        )}

                        <div className="wsupc-clues-title">
                            Story clues
                        </div>

                        <div className="wsupc-clues">
                            {(item.pictureClues ?? []).map(
                                (clue: string, i: number) => (
                                    <span
                                        className="wsupc-clue"
                                        key={i}
                                    >
                                        {clue}
                                    </span>
                                )
                            )}
                        </div>

                        <div className="wsupc-structure">
                            <div className="wsupc-structure-item">
                                <strong>Beginning</strong>
                                <span>Who and where?</span>
                            </div>

                            <div className="wsupc-structure-item">
                                <strong>Middle</strong>
                                <span>What happens?</span>
                            </div>

                            <div className="wsupc-structure-item">
                                <strong>Ending</strong>
                                <span>How does it finish?</span>
                            </div>
                        </div>

                        <div className="wsupc-lines">
                            {Array.from({
                                length: item.writingLines ?? 5
                            }).map((_, i) => (
                                <div className="wsupc-line" key={i} />
                            ))}
                        </div>
                    </div>
                ))}
            </div>
        </div>
    );
}