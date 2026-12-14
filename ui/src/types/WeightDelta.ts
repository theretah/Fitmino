import type { WeightDeltaKind } from "./enums";

export interface WeightDeltaDTO {
  kind: WeightDeltaKind;
  /** kg versus the previous log; only when kind is "Change". */
  diff: number | null;
  /** Whether the change moves toward the target weight; only when kind is "Change". */
  good: boolean | null;
}
