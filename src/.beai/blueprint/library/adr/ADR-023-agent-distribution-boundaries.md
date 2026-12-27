---
summary: "Authors: for agent distribution boundaries, review target fit before adoption."
title: agent distribution boundaries
type: adr
status: template
profile: core
author: "[FILL: target owner]"
createdDateTime: "[FILL: UTC creation time]"
timestamp: "[FILL: UTC update time]"
---

# ADR-023: agent distribution boundaries

Candidate. Review before adopting.

## Decision

- Keep one reviewed skill source and generate separate artifacts for each supported client.
- Keep client packaging separate from server distribution and authentication.
- Declare dependencies explicitly; a manifest or installed package does not prove a working protected call.
- Verify the current client format before publishing. Do not copy another project's manifests, app IDs or endpoints.

## Context

Client packages and server runtimes have different installation and authentication requirements.

## Alternatives and consequences

A single universal bundle reduces packaging work but can misrepresent client support. Separate packages cost additional validation.

## Verification and review

Check target requirements, relevant contracts and representative evidence. Document checks do not prove runtime behavior.
Review when client support, workload, hosting or data sensitivity changes.
