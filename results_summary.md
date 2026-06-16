# Results Summary

## Simplified Baseline

- Trained for 200,000 steps.
- Reward improved from negative values to positive values.
- Peak reward was about 0.647.
- Exported model: `PickPlace.onnx`.
- Used as the successful demonstration for the project.

## URDF Niryo One Extension

- Trained for 200,000 steps.
- Final mean reward was about -0.951.
- Exported model: `NiryoPickPlace.onnx`.
- The policy did not converge.

## Interpretation

The simplified direct end-effector control setup was easier for PPO to learn because it reduced the complexity of the control problem and kept actions closely aligned with task progress.

The URDF Niryo One extension was harder because the policy had to learn coordinated joint-level control across six continuous actions. This increased the exploration difficulty and made reward assignment less direct.

Future work should consider curriculum learning, a reduced action space, inverse kinematics, denser rewards, and longer training.
