# Development backlog

These are proposals and investigation notes. Reproduce reported behavior on a copied save before changing the implementation.

## Reproduce village transaction reports

The June 2026 report described an unchanged village purse after a sale.
Use a copied save and compare manual and automated sales of the same
quantity at the same village. Record unit quotes, tracked count and cost,
player gold, village funds, inventory and XP before confirmation and after
reopening. Compare a tracked stack with a mixed stack using the
[purchase ledger rules](trade-mechanics.md). Separate an unchanged UI
value from a missed transfer. Send confirmed execution differences to Core.

## Optional market-depth regression cases

The retired comparison planner estimated alternate outcomes for one stop.
If revisiting saturation, use the [offline benchmark](../scripts/trade-benchmark/README.md)
to check flat quotes, protected reserves, price-scale invariance and the
observed Ortysia stopping point. Reconstruct inputs before adopting any
historical expected numbers. A projected margin is not realized Trade XP.
Keep the shadow planner and comparison switches out of shipped builds.
