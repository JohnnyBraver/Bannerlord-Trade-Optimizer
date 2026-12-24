# Development backlog

These are proposals and investigation notes. Reproduce reported behavior on a copied save before changing the implementation.

## Investigate live caravan trade quotes

Caravans can present unusually favorable sale offers. Investigate how the game
calculates and exposes the prices displayed in the trade screen, including when
the encounter is outside a settlement. Capture the live player-side sell and
buy quotes and compare them with the displayed prices and confirmed transfers.
Verify whether quotes remain flat across the available quantity and identify
any merchant gold, stock or execution limits.

Trace the inventory logic and UI price sources to determine why favorable
offers may be missed or rejected by the optimizer. Distinguish executable
caravan quotes from market comparison references and trade rumors. Evaluate
how to use valid live quotes in sale decisions when category averages are
unavailable, while preserving reserves, purchase-basis rules and existing
execution safeguards. Add diagnostics and regression coverage for favorable,
unfavorable and unsupported encounters before changing selection behavior.

## XP conversion cost basis

The immediate-sale veto can favor a higher cost basis by rejecting conversions
whose projected sales qualify immediately. Selling a large untracked stack into
an already cheap market can depress the rebuy price and establish a low weighted
purchase basis worth retaining for future profitable sales.

Remove the immediate-sale veto for XP conversions and rank feasible conversions
by weighted rebuy cost per unit. Retain the opening buy signal, reservations,
merchant funds, purchase limits and budget checks. Once converted, protect the
rebought quantity from further sales during the same trading pass, including
swaps. Leave it in inventory with its new purchase basis and evaluate it with
the normal sale rules on a later pass. Keep ordinary reverse-trade protection
and prevent repeated conversions of tracked goods.

Use the [offline benchmark](../scripts/trade-benchmark/README.md) and copied
saves to compare the current veto with deferred sale evaluation. Test full
and partial conversions across towns, prosperity levels and stack sizes.
Measure weighted rebuy basis, spread paid, subsequent eligible sale quantities,
realized proceeds and observed Trade XP. Verify that converted units remain in
inventory through the current pass. Compare against selling the original
goods without conversion and holding them for later markets. Account for
falling bids across the whole stack and verify merchant funds, reserves,
purchase limits and budget. The benchmark currently omits conversion and XP,
so extend it or use controlled in-game tests for those measures.

A lower basis may increase credited profit, but the spread is a real cost and
XP gains still need verification. Check repeated visits for unnecessary sell/buy
cycles.

## Reproduce village transaction reports

A village sale can leave the displayed village purse unchanged in the trade UI.
Use a copied save and compare manual and automated sales of the same
quantity at the same village. Record unit quotes, tracked count and cost,
player gold, village funds, inventory and XP before confirmation and after
reopening. Compare a tracked stack with a mixed stack using the
[purchase ledger rules](trade-mechanics.md). Separate an unchanged UI
value from a missed transfer. Send confirmed execution differences to Core.

## Optional market-depth regression cases

The retired comparison planner estimated alternate outcomes for one stop.
If revisiting saturation, use the [offline benchmark](../scripts/trade-benchmark/README.md)
to check flat quotes, protected reserves, price-scale invariance and
observed high-volume town saturation stopping points. Reconstruct inputs before adopting any
historical expected numbers. A projected margin is not realized Trade XP.
Keep the shadow planner and comparison switches out of shipped builds.
