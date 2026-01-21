# 🎧 AI 기반 언어 학습 보조 프로그램 (C#)
> **OpenAI Whisper 모델을 활용한 실시간 음성 인식 및 학습 피드백 시스템**

---

## 💡 프로젝트 개요
사용자의 음성을 인식하여 텍스트로 변환하고, 이를 바탕으로 언어 학습(발음 교정, 번역 등)을 보조하는 데스크톱 애플리케이션입니다. 시각적 UI보다는 **C# 환경에서의 AI 모델 통합 및 효율적인 데이터 처리 파이프라인 구축**에 초점을 맞췄습니다.

---

## 🏗️ 시스템 아키텍처 (System Architecture)

실행 화면 대신 시스템의 흐름을 기술적으로 정의했습니다.

1. **Audio Input**: C# `.NET` 환경에서 사용자의 음성 데이터 수집 및 버퍼링
2. **AI Inference (Whisper)**: 수집된 음성 데이터를 **OpenAI Whisper** 모델에 전달하여 고정밀 Speech-to-Text(STT) 수행
3. **Data Processing**: 변환된 텍스트 데이터의 형태소 분석 및 학습 데이터 매칭
4. **UI Output**: C# WinForms/WPF 인터페이스를 통한 학습 결과 시각화

---

## 🚀 주요 기술적 도전 (Technical Challenges)

* **Cross-Language Integration**: Python 기반의 Whisper 모델을 C# 환경에서 효율적으로 호출하기 위해 `Process` 클래스 활용 및 입출력 스트림 최적화 로직을 구현했습니다.
* **Real-time Performance**: 음성 데이터의 실시간 처리를 위해 비동기 프로그래밍(`async/await`)을 적극 활용하여 UI 스레드 점유를 최소화했습니다.
* **Whisper Model Optimization**: 로컬 환경의 자원을 고려하여 모델의 크기(Tiny, Base 등)에 따른 인식 정확도와 속도 간의 트레이드오프를 분석했습니다.

---

## 🛠️ 기술 스택 (Tech Stack)

| Category | Details |
| :--- | :--- |
| **Language** | C# (.NET Framework / .NET 6+) |
| **AI Model** | OpenAI Whisper (Speech-to-Text) |
| **Tools** | Visual Studio, Git |
| **Data Handling** | JSON serialization for inter-process communication |

---
