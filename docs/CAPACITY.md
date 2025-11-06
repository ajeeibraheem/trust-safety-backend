Assumptions
- 1k images/hour, 100k comments/hour, 100 RPS, p95≤50ms for non-upload calls.

Traffic & Storage
- Writes: comments ~27.8/s; posts ~0.28/s.
- Event size ~300B => ~30MB/h events for comments.
- Read model comments ~400B => ~40MB/h.
- ~1GB/day including indexes at these rates.

Compute (baseline)
- API: 2× (1 vCPU, 1.5GB RAM).
- DB: 2 vCPU, 8GB RAM + gp3 3000 IOPS.
- Optional Redis for hot paths.
