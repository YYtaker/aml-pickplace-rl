FROM python:3.10-slim

WORKDIR /workspace

RUN python -m pip install --upgrade pip

# This image only provides the Python trainer environment.
# The Unity Editor and Unity simulation must be run locally, outside Docker.
RUN pip install --no-cache-dir \
    mlagents==1.1.0 \
    onnx==1.15.0 \
    tensorboard \
    --extra-index-url https://download.pytorch.org/whl/cpu \
    torch==2.2.1+cpu

CMD ["bash"]
