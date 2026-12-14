using kids_app.Dto.Addition;
using kids_app.Dto.GenratedWorkSheet;
using kids_app.Models;
using kids_app.Services.Configurations;
using kids_app.Services.Configurations.Addition;
using kids_app.Services.Shared;
using Microsoft.Extensions.Options;
using Org.BouncyCastle.Asn1.Cmp;
using System.Configuration;
using System.Text.Json;

namespace kids_app.Services
{
    public partial class Grade2WorksheetGenerationService : WorksheetGenerationBaseService
    {
        public override GeneratedQuestion GenerateQuestion(
    int questionNumber,
    QuestionType questionType,
    int levelId,
    int difficultyId,
    string? visualStyleName,
    List<string> visualIcons,
    HashSet<int> usedNumbers,
    List<VisualStyleItem>? visualStyleItems = null,
    HashSet<string>? usedGameCombinations = null)
        {
            if (questionType == null)
            {
                throw new ArgumentNullException(nameof(questionType));
            }

            if (usedNumbers == null)
            {
                throw new ArgumentNullException(nameof(usedNumbers));
            }
            //?? -> null-coalescing operator.
            //"If usedGameCombinations or visualicons doesn't exist yet, create a new HashSet. Otherwise, keep the existing one.
            usedGameCombinations ??= new HashSet<string>();
            visualIcons ??= new List<string>();

            string code = questionType.Code?.Trim().ToUpperInvariant() ?? string.Empty;


            if (!string.IsNullOrWhiteSpace(code))
            {
                return code switch
                {
                    "IDENTIFY" =>
                        GenerateIdentifyOddEven(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, visualStyleName, usedGameCombinations),

                    "CIRCLE_ODD" =>
                        GenerateCircleOdd(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedNumbers),

                    "CIRCLE_EVEN" =>
                        GenerateCircleEven(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedNumbers),

                    "TRUE_FALSE" =>
                        GenerateTrueFalse(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedNumbers),

                    "OBJECT_COUNT" =>
                        GenerateCountObjects(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, visualIcons),

                    "MATCH_ODD_EVEN" =>
                        GenerateMatchOddEven(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedNumbers),

                    "SORTING" =>
                        GenerateSorting(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedNumbers),

                    "SORT_ODD_EVEN" =>
                        GenerateSorting(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedNumbers),

                    "PATTERN" =>
                        GeneratePattern(questionNumber, questionType.QuestionTypeId, difficultyId, visualStyleName, visualIcons),

                    "ODD_EVEN_PATTERNS" =>
                        GeneratePattern(questionNumber, questionType.QuestionTypeId, difficultyId, visualStyleName, visualIcons),

                    "MISSING_NUMBER" =>
                        GenerateMissingNumber(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedNumbers),

                    "REASONING" =>
                        GenerateReasoning(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedNumbers),

                    "HOW_MANY_ALTOGETHER" =>
                        GenerateHowManyAltogether(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, visualIcons),

                    "COUNT_ADD_CHOOSE" =>
                        GenerateAdditionOptions(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, visualIcons),

                    "MATCH_OBJECTS_NUMBER" =>
                        GenerateMatchObjectsNumber(questionNumber, questionType.QuestionTypeId, difficultyId, visualIcons),

                    "COMPLETE_ADDITION_SENTENCE" =>
                        GenerateCompleteAdditionSentence(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, visualIcons),

                    "NUMBER_LINE_ADDITION" =>
                        GenratedNumberLineAddition(questionNumber, questionType.QuestionTypeId, difficultyId),

                    "TWO_JUMP_ADDITION" =>
                        GenrateTwoJumpAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId),

                    "CHOOSE_CORRECT_NUMBER_LINE" =>
                        GenerateChooseCorrectNumberLine(questionNumber, questionType.QuestionTypeId, levelId, difficultyId),

                    "BRIDGE_TEN" =>
                        GenerateBridgeTen(questionNumber, questionType.QuestionTypeId, difficultyId, visualStyleName, visualIcons),

                    "NUMBER_BOND_MISSING" =>
                        GenerateMissingNumberBond(questionNumber, questionType.QuestionTypeId, levelId, difficultyId),

                    "TRUE_OR_FALSE" =>
                        GenrateTrueOrFalseAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId),

                    "MAKE_FIVE_TO_FIFTEEN" =>
                        GenerateMakeFiveToFifteen(questionNumber, questionType.QuestionTypeId, difficultyId),

                    "SOLVE_THE_DOUBLE" =>
                        GenerateSolveDouble(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, null, visualIcons),
                    "DOUBLE_PLUS_ONE" =>
                       GenerateSolveDouble(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, 1, visualIcons),

                    "DOUBLE_PLUS_TWO" =>
                        GenerateSolveDouble(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, 2, visualIcons),

                    "DOUBLE_PLUS_THREE" =>
                      GenerateSolveDouble(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, 3, visualIcons),

                    "DICE_GAME_ADDITION" =>
                         GenerateDiceGameAdditionQuestions(questionNumber, questionType.QuestionTypeId, difficultyId, usedGameCombinations),

                    "FINGER_GAME_ADDITION" =>
                        GenerateFingerGameAdditionQuestions(questionNumber, questionType.QuestionTypeId, difficultyId, usedGameCombinations),
                    "NUMBER_GRID_MAZE" =>
                        GenerateNumberGridMaze(questionNumber, questionType.QuestionTypeId, levelId, difficultyId),

                    "ON_PATH_AND_OFF_PATH_ADDITION" =>
                        GeneratePathAndOffPathAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, visualIcons),

                    "FIXED_RULE_CARD_ADDITION" =>
                        GenerateFixedRuleCardAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId),

                    "DOMINO_CHAIN_ADDITION" =>
                        GenerateDominoChainAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedGameCombinations),

                    "MOVING_STILL_OBJECTS_ADDITION" =>
                        GenerateMovingStillObjectsAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, visualIcons),

                    "ADDITION_PYRAMID" =>
                        GenerateAdditionNumberBondTree(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedGameCombinations),

                    "NUMBER_BOND_SPIDER" =>
                        GenerateNumberBondSpider(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedGameCombinations),

                    "BALANCING_SEESAW" =>
                        GenerateBalancingSeesaw(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedGameCombinations),

                    "ADD_TENS_ONES" =>
                        GenerateAddTensAndOnes(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, visualStyleName, visualIcons, usedGameCombinations),

                    "CROSS_GRID_ADDITION" =>
                        GenerateCrossGridAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedGameCombinations),

                    "MISSING_OPERATION_SWITCH" =>
                         GenerateMissingOperationSwitch(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedGameCombinations),

                    "ADD_TWO_SINGLE_DIGIT" =>
                        GenerateMentalAdditionTwo(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, missingAddend: false, usedGameCombinations),

                    "ADD_TWO_SINGLE_DIGIT_MISSING" =>
                        GenerateMentalAdditionTwo(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, missingAddend: true, usedGameCombinations),

                    "ADD_THREE_SINGLE_DIGIT" =>
                        GenerateMentalAdditionMultiple(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, numberCount: 3, missingAddend: false, usedGameCombinations),

                    "ADD_THREE_SINGLE_DIGIT_MISSING" =>
                        GenerateMentalAdditionMultiple(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, numberCount: 3, missingAddend: true, usedGameCombinations),

                    "ADD_FOUR_SINGLE_DIGIT" =>
                        GenerateMentalAdditionMultiple(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, numberCount: 4, missingAddend: false, usedGameCombinations),

                    "ADD_FOUR_SINGLE_DIGIT_MISSING" =>
                        GenerateMentalAdditionMultiple(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, numberCount: 4, missingAddend: true, usedGameCombinations),

                    "ADD_WHOLE_TENS" or "ADD_WHOLE_TENS_MISSING" or "ADD_WHOLE_TENS_THREE" or "ADD_WHOLE_TENS_THREE_MISSING" or
                    "ADD_WHOLE_TENS_FOUR" or "ADD_WHOLE_TENS_FOUR_MISSING" or "COMPLETE_NEXT_TEN" or "ADD_BY_COMPLETING_WHOLE_TENS" =>
                        GenerateWholeTensAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, usedGameCombinations),

                    "ADD_WHOLE_HUNDREDS" or "ADD_WHOLE_HUNDREDS_THREE" or "ADD_WHOLE_HUNDREDS_MISSING" or "ADD_WHOLE_HUNDREDS_TO_THOUSAND" =>
                        GenerateWholeHundredsAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, usedGameCombinations),

                    "VERTICAL_ADD_TWO_CARRY" or "VERTICAL_ADD_TWO_NO_CARRY" or "VERTICAL_ADD_THREE_NO_CARRY" or
                    "VERTICAL_ADD_THREE_CARRY" or "VERTICAL_ADD_FOURE_NO_CARRY" or "VERTICAL_ADD_FOURE_CARRY" =>
                       GenerateVerticalAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, usedGameCombinations),

                    "TWIN_CHANNEL_MISSING" or "TWIN_CHANNEL_BALANCE" =>
                      GenerateTwinChannelDataSieve(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, usedGameCombinations),

                    "GRID_MYSTERY_COORDINATE_ADDITION" =>
                        GenerateGridMysteryCoordinateAddition(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedGameCombinations),

                    "THRESHOLD_WALL_SPILLOVER" =>
                       GenerateThresholdWallSpillover(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedGameCombinations),

                    "FOLLOW_ADDITION_PATH" =>
                       GenerateAdditionPath(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, usedGameCombinations),

                    "OBJECT_SUBTRACTION_RESULT" or "OBJECT_SUBTRACTION_MISSING_TAKEAWAY" or "OBJECT_SUBTRACTION_MISSING_START" or "OBJECT_GROUP_DIFFERENCE" or
                    "OBJECT_SUBTRACTION_EQUALIZE" or "OBJECT_SUBTRACTION_CHOOSE_RESULT" =>
                        GenerateSubtractionWithObjects(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, visualIcons, usedGameCombinations),

                    "NUMBER_LINE_WRONG_LANDING" or "NUMBER_LINE_MISSING_START" or "NUMBER_LINE_MISSING_JUMPS" or
                     "NUMBER_LINE_FIND_DISTANCE" or "NUMBER_LINE_SUBTRACTION_SEQUENCE" =>
                        GenerateSubtractionNumberLine(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, usedGameCombinations),

                    "FACT_FAMILY_CHOOSE_CORRECT" or "FACT_FAMILY_ODD_ONE_OUT" or
                    "FACT_FAMILY_TRUE_FALSE" or "FACT_FAMILY_MISSING_EQUATION" =>
                        GenerateSubtractionFactFamily(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, usedGameCombinations),

                    "CROSS_OUT_OBJECTS" or "DRAW_AND_CROSS_OUT" or "CHOOSE_TAKE_AWAY" or "MISSING_NUMBER_SUBTRACTION" =>
                        GenerateSubtractionActionQuestion(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, visualIcons, usedGameCombinations),

                    "NUMBER_SUBTRACTION_RESULT" or "NUMBER_SUBTRACTION_MISSING_START" or
                    "NUMBER_SUBTRACTION_CHOOSE_RESULT" or "NUMBER_SUBTRACTION_MISSING_TAKEAWAY" =>
                         GenerateSubtractionWithNumbers(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, questionType, usedGameCombinations),

                    "UNFILLED_LEVEL_SHIFT" or "MYSTERY_STORAGE_CHEST" or "CALENDAR_SUBTRACTION_MISSING_DAYS" =>
                          GenerateVisualSubtractionQuestion(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,visualIcons,usedGameCombinations),

                    "BROKEN_FUSE_COUNTDOWN_TRACK" or "DUAL_EXIT_COUNTDOWN_SPLIT" or "TARGET_LANDMARK_BRAKING_TRACK" or "LOOP_DE_LOOP_PORTAL_WARP" =>
                        GenerateCountdownLoopTrack(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,usedGameCombinations),

                     "STORY_GIVE_AWAY_TWICE" or
                        "STORY_BUS_PASSENGERS" or "STORY_SPEND_TWICE" or "STORY_USE_SUPPLIES" =>
                            GenerateTwoStepSubtractionStory(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,usedGameCombinations),

                     "DETECTIVE_MISSING_NUMBER" or "DETECTIVE_FIND_ERROR" or "DETECTIVE_MATCH_EQUATION" or "DETECTIVE_NUMBER_CHAIN" =>
                            GenerateSubtractionDetective(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,usedGameCombinations),
                    "SUBTRACT_WITHIN_ZERO_TEN" or"SUBTRACT_BY_COUNTING_BACK" or"SUBTRACT_BY_COUNTING_UP" or"MISSING_MINUEND_OR_SUBTRAHEND_WITHIN_TEN" or"SUBTRACT_WITHIN_ONE_TWENTY" or
                    "SUBTRACT_ONE_DIGIT_FROM_ONE_HUNDREDD_NO_REGROUPING" or
                    "SUBTRACT_ONE_DIGIT_FROM_ONE_HUNDREED_MISSING_NUMBERS" or"SUBTRACT_WHOLE_TENS" or"SUBTRACT_WHOLE_TENS_MISSING_NUMBERS" or"SUBTRACT_FROM_WHOLE_TENS"
                        => GenerateMentalSubtraction(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,usedGameCombinations),
                    "PIXEL_COLOR_BY_DIFFERENCE" or "PIXEL_FIX_BROKEN_SQUARES" or "PIXEL_MATCH_DIFFERENCE" or "PIXEL_MISSING_EQUATION" =>
                            GenerateSubtractionPixelMystery(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,usedGameCombinations),
                    "VAULT_CIPHER_CODE" or "VAULT_SECURITY_FILTER" or "VAULT_LOCK_RANKING" or "VAULT_NUMBER_TILE_KEY" =>
                            GenerateSubtractionEscapeVault(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,usedGameCombinations),
                    "NUMERIC_COMPENSATION_BRIDGE" or "NUMERIC_EQUATION_BALANCER" or "NUMERIC_TARGET_DIFFERENCE_BUILDER" or "NUMERIC_DIFFERENCE_PATTERN_CHECK" =>
                            GenerateSubtractionNumberStrategyLab(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,usedGameCombinations),

                    "NUMERIC_REVERSE_DIGIT_DIFFERENCE" or "NUMERIC_BORROWING_PREDICTOR" or "NUMERIC_DIGIT_CLUE_RECONSTRUCTION" or "NUMERIC_MAXIMUM_DIFFERENCE" =>
                            GenerateSubtractionNumberPropertiesLab(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,usedGameCombinations),

                    "CONSTRAINT_DIFFERENCE_WINDOW" or "CONSTRAINT_OPERAND_CHANGE_IMPACT" or "CONSTRAINT_MINIMUM_ADJUSTMENT" or "CONSTRAINT_COUNT_VALID_PAIRS" =>
                        GenerateSubtractionConstraintEngineering(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,usedGameCombinations),


                    "ALGORITHM_COLUMN_ALIGNMENT" or "ALGORITHM_REGROUP_TRACE" or "ALGORITHM_PARTIAL_DIFFERENCE_ASSEMBLY" or "ALGORITHM_INVERSE_VERIFICATION" =>
                        GenerateSubtractionAlgorithmStudio(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,questionType,usedGameCombinations),

                    "MULTIPLICATION_REGROUPING_WORKED_STEPS" or "MULTIPLICATION_EXPANDED_FORM_DECOMPOSITION" or "MULTIPLICATION_MISSING_DIGIT_COLUMN" =>
                        GenerateMultiplicationAdvance(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,usedGameCombinations),

                    "DIVISION_QUOTIENT_REMAINDER_EQUATION" or "DIVISION_MULTI_STEP_GROUPING" or "DIVISION_MISSING_DIVISION_DIGIT" =>
                        GenerateDivisionAdvance(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,usedGameCombinations),

                    "MULTIPLICATION_TWO_STAGE_BUNDLE_PUZZLE" or  "MULTIPLICATION_CONSTRAINT_SATISFACTION" =>
                        GenerateMultiplicationAdvancePuzzle(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,usedGameCombinations),

                    "DIVISION_QUOTIENT_CHAIN_PUZZLE" or "DIVISION_REMAINDER_CONTEXT_DECISION" =>
                        GenerateDivisionAdvancePuzzle(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,usedGameCombinations),


                    "MULTIPLICATION_SQUARE_PERIMETER" or "MULTIPLICATION_REPEATED_MEASUREMENT_TOTAL" or "MULTIPLICATION_REPEATED_TIME_BLOCKS" =>
                        GenerateMultiplicationMeasurement(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,usedGameCombinations),

                    "DIVISION_SQUARE_SIDE_FROM_PERIMETER" or "DIVISION_MEASUREMENT_LENGTH_PER_GROUP" or "DIVISION_TIME_PER_ACTIVITY" =>
                        GenerateDivisionMeasurement(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,usedGameCombinations),
                    "MULTIPLICATION_TWO_DIGIT_BY_TWO_DIGIT" or "MULTIPLICATION_MISSING_SECOND_FACTOR" or "MULTIPLICATION_MISSING_FIRST_FACTOR" or "MULTIPLICATION_BY_FIVE_TEN_HUNDREED" =>
                            GenerateAdvancedMultiplicationNumericalDigit(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,usedGameCombinations),

                    "DIVISION_MISSING_DIVISOR" or "DIVISION_MISSING_DIVIDEND" or "DIVISION_TWO_DIGIT_QUOTIENT" or "DIVISION_BY_FIVE_TEN_HUNDREED" =>
                        GenerateAdvancedDivisionNumericalDigit(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,usedGameCombinations),
                    "IDENTIFY_UPPER_LOWER_CASE_LETTERS" =>
                                               GenerateIdentifyUpperLowerCase(questionNumber, questionType.QuestionTypeId, levelId, difficultyId, usedGameCombinations),

                    "MATCH_UPPER_LOWER_CASE_LETTERS" or "FIND_THE_MISSING_LETTERS" or "ARRANGE_LETTERS_ALPHA_ORDER" =>
                            GenerateReadingFundamentalsQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "IDENTIFY_BEGINNING_SOUNDS" or "IDENTIFY_ENDING_SOUNDS" or "MATCH_LETTERS_WITH_SOUNDS" or "CHOOSE_THE_CORRECT_SOUND" =>
                        GeneratePhonicsSoundsQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "IDENTIFY_SIGHT_WORDS" or "COMPLETE_MISSING_SIGHT_WORDS" or "MATCH_WORDS_WITH_PICTURES" or "CHOOSE_THE_CORRECT_WORD" =>
                        GenerateSightWordsQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "FIND_MATCHING_RHYMING_WORDS" or "CHOOSE_THE_ODD_RHYMING_WORDS" or "COMPLETE_RHYMING_PAIRS" or "MATCH_PICTURES_WITH_RHYMING_WORDS" =>
                       GenerateRhymingWordsQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),
                    "READ_AND_IDENTIFY_WORDS" or "ARRANGE_LETTERS_TO_MAKE_WORDS" or "COMPLETE_MISSING_LETTERS_IN_WORDS" =>
                        GenerateVocabularyDevelopmentQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),
                    "READING_AND_UNDERSTAND_SIMPLE_SENTENCES" or "CHOOSE_THE_CORRECT_SENTENCE" or "COMPLETE_MISSING_WORDS" or "ARRANGE_WORDS_TO_FORM_SENTENCES" =>
                        GenerateSimpleSentencesQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),
                    "TRACE_LOWERCASE_LETTERS" or "WRITE_THE_MISSING_LETTERS" or "COPY_THE_GIVEN_LETTERS" =>
                  GenerateWritingLetterQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "WRITE_LETTER_IN_ORDER" or "COMPLETE_THE_MISSING_LETTERS" or "WRITE_UPPER_LOWER_PAIRS" or "IDENTIFY_WRITE_THE_LETTER" =>
                        GenerateAlphabetWritingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),
                    "TRACE_THE_GIVEN_WORDS" or "COPY_THE_GIVEN_WORDS" or "WRITE_THE_FIRST_LETTER_OF_PIC" or "WRITE_THE_LAST_LETTER_OF_PIC" =>
                          GenerateWritingWordsQuestion(questionNumber, questionType, levelId, difficultyId, visualStyleItems ?? new List<VisualStyleItem>(), usedGameCombinations),

                    "TRACE_STRAIGHT_LINES" or "TRACE_CURVED_LINES" or "TRACE_ZIGZAG_LINES" or "COMPLETE_DROWING_PATTERN" =>
                         GeneratePreWritingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),
                    "TRACE_WRITE_LETTERS" or "CORRECT_THE_INCORRECTLY_WRITTEN_LETTER" or "CHOOSE_CORRECTLY_FORMED_LETTER" or "WRITE_LETTERS_ON_HANDWRITING_LINES" =>
                        GenerateLetterFormationQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "COPY_WORDS_NEATLY" or "REWRITE_MESSY_WORDS_NEATLY" or
                    "COMPLETE_WORDS_USING_HANDWRITING_LINES" or "MAINTAIN_CORRECT_LETTER_SPECING" => GenerateWordHandwritingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "WRITE_THE_NAME_OF_THE_PIC" or "COMPLETE_MISSING_LETTER_WORDS" or "REARRANGE_LETTERS_TO_MAKE_WORDS" or "WRITE_WORDS_USING_GIVEN_LETTERS"
                    => GenerateWordBuildingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "COMPLETE_MISSING_WORDS_IN_SENTENCES" or "WRITE_SENTENCES_USING_GIVEN_WORDS" or "CORRECT_THE_JUMBLE_SENTENCES"
                    => GenerateSentenceWritingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "DESCRIBE_PIC_IN_ONE_SENTENCE" or "WRITE_SENTENCES_ABOUT_OBJECT" or "WRITE_SENTENCE_USING_PIC_CLUES" or "COMPLETE_THE_GIVEN_SENTENCE"
                    => GenerateGuidedSentenceWritingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "WRITE_ABOUT_PIC" or "DESCRIBE_WHAT_YOU_SEE" or "WRITE_THREE_THINGS_ABOUT_PIC" or "COMPLETE_PICTURE_DESCRIPTION"
                    => GeneratePictureBasedWritingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "COMPLETE_A_SHORT_STORY" or "ARRANGE_STORY_EVENTS_IN_ORDERS" or "WRITE_STORY_USING_PIC_CLU" or "GIVE_SUITABLE_TITLE_TO_A_STORY"
                    => GenerateStoryWritingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "WRITE_ABOUT_YOURSELF" or "WRITE_ABOUT_YOUR_FAMILY" or "WRITE_ABOUT_YOUR_FAV_ANIMAL" or "WRITE_ABOUT_YOUR_FAV_PLACE"
                    => GeneratePersonalWritingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "WRITE_GREETING_CARD" or "WRITE_SIMPLE_INVITATION" or "WRITE_SHORT_MESSAGE" or "WRITE_FEW_LINE_ABOUT_DAILY_ROUTINE"
                    => GenerateFunctionalWritingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),
                    "OBSERVE_AND_ANSWER" or "FIND_HIDDEN_DETAILS" or "PICTURE_PREDICTION" =>
                      GeneratePictureBasedReadingQuestion(questionNumber, questionType, levelId, difficultyId, visualStyleName, visualIcons, usedNumbers, usedGameCombinations),

                    "CHARACTERFEELING" or "CHARACTER_FEELING" or "CHARACTERACTION" or "CHARACTER_ACTION" or "STORY_PROBLAM_AND_SOLUTION" or "STORY_PROBLEM_AND_SOLUTION" or "IDENTIFY_THE_MORAL"
                        => GenerateStoryUnderstandingQuestion(questionNumber, questionType, levelId, difficultyId),

                    "PREDICT_THE_ENDING" or "READ_BETWEENTHE_LINE" or "FIND_IMPLIED_MEANING" or "IDENTIFY_HIDDEN_CLUES" =>
                        GenerateStoryInferenceQuestion(questionNumber, questionType, levelId, difficultyId, usedGameCombinations),

                    "FIND_EVIDENCE_IN_TEXT" or "IDENTIFY_INCORRECT_INFO" or "FIND_SUPPORTING_SENTENCES" or "FACT_VERIFICATION" =>
                   GenerateTextEvidenceQuestion(questionNumber, questionType, levelId, difficultyId, usedGameCombinations),

                    "FIND_THE_HIDDEN_WORD" or "DECODE_WORD_CLUES" or "GUESS_THE_MYSTERY_WORD"
                   => GenerateWordMysteryQuestion(questionNumber, questionType, levelId, difficultyId, usedGameCombinations),

                    "WORD_ANALOGIES" or "COMPLETE_WORD_RELATIONSHIPS" or "IDENTIFY_RELATED_WORDS" =>
                       GenerateWordRelationshipsQuestion(questionNumber, questionType, levelId, difficultyId, usedGameCombinations),
                    "CHOOSE_THE_BEST_WORD" or "REPLACE_THE_UNDERLINED_WORD" or "GUESS_MEANING_FROM_CONTEXT" =>
                    GenerateWordUsageQuestion(questionNumber, questionType, levelId, difficultyId, usedGameCombinations),

                    "BUILD_WORDS_FROM_ROOTS" or "PREFIX_AND_SUFFIX_CHALLENGES" or "CREATE_NEW_WORDS" =>
                    GenerateWordBuildingQuestiones(questionNumber, questionType.QuestionTypeId, questionType.Code, levelId, difficultyId, usedGameCombinations),

                    "IDENTIFY_SOUND_DIFF" or "BLEND_PHONEMES" or "SEGMENT_PHONEMES" =>
                         GeneratePhonemeQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code!, levelId, difficultyId, usedGameCombinations),

                    "DECODE_NEW_WORDS" or "DECODE_PSEUDO_WORDS" =>
                              GenerateWordDecodingQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code!, levelId, difficultyId, usedGameCombinations),

                    "COUNT_SYLLABLES" or "DIVIDE_WORDS_INTO_SYLLABLES" or "IDENTIFY_STRESS_PATTERNS" =>
                            GenerateSyllableQuestion(questionNumber, questionType.QuestionTypeId, questionType.Code!, levelId, difficultyId, usedGameCombinations),
                    "ARRANGE_MIXED_UP_EVENTS" or "IDENTIFY_MISSING_EVENTS" or "COMPLETE_THE_STORY_TIMELINE" =>
                            GenerateStorySequenceQuestion(questionNumber, questionType, levelId, difficultyId, usedGameCombinations),
                    "ODD_EVEN_PAIRING_REMAINDER" or "ODD_EVEN_COUNT_SET" or "ODD_EVEN_SUM_PARITY" =>
                        OddEvenQuestionGenerator.Generate(questionNumber,questionType.QuestionTypeId,code,levelId,difficultyId,visualIcons,usedGameCombinations),
                    "ODD_EVEN_SHAPE_CORNER_PARITY" =>
                        GenerateShapeCornerParity(questionNumber,questionType.QuestionTypeId,levelId,difficultyId,usedGameCombinations),

                    "ODD_EVEN_RULE_VALIDATION" or "ODD_EVEN_OPERATION_TABLE" or "ODD_EVEN_CONSECUTIVE_PAIR_REASONING" or "ODD_EVEN_SAME_PARITY_PAIR" =>
                        GenerateOddEvenWithRuleChecker(questionNumber,questionType,levelId,difficultyId,usedGameCombinations),

                    _ => throw new ArgumentException(
                   $"Question type '{questionType.TypeName}' " +
                   $"with code '{questionType.Code}' " +
                   "is not supported by WorksheetQuestionGenerator.")
                };
            }
            throw new ArgumentException($"Question type '{questionType.TypeName}' has an empty or null code.");

        }

    }
}
