import XCTest
import Vision

final class SafariFlow: XCTestCase {
    private let safari = XCUIApplication(bundleIdentifier: "com.apple.mobilesafari")

    // 화면 픽셀에서 읽은 글자로 실제 웹 게임의 전환을 확인한다.
    private func words() throws -> String {
        let image = try XCTUnwrap(safari.screenshot().image.cgImage)
        let request = VNRecognizeTextRequest()
        request.recognitionLevel = .accurate
        request.usesLanguageCorrection = false
        request.recognitionLanguages = ["en-US", "ko-KR"]
        try VNImageRequestHandler(cgImage: image).perform([request])
        return (request.results ?? []).compactMap { $0.topCandidates(1).first?.string }
            .joined(separator: " ").lowercased()
    }

    private func screen(_ name: String) {
        let attachment = XCTAttachment(screenshot: safari.screenshot())
        attachment.name = name
        attachment.lifetime = .keepAlways
        add(attachment)
    }

    private func waitForWords(_ candidates: [String], limit: TimeInterval, name: String) throws {
        let deadline = Date().addingTimeInterval(limit)
        var observed = ""
        repeat {
            observed = try words()
            let compact = observed.replacingOccurrences(of: " ", with: "")
            if candidates.contains(where: { compact.contains($0) }) {
                print("BRASSWIND_SAFARI \(name) \(observed.prefix(380))")
                screen(name)
                return
            }
            Thread.sleep(forTimeInterval: 1)
        } while Date() < deadline
        screen("failed-" + name)
        throw NSError(domain: "SafariFlow", code: 1, userInfo: [NSLocalizedDescriptionKey: "\(name) 화면 미검출. 마지막 글자 \(observed.prefix(450))"])
    }

    private func tap(_ px: CGFloat, _ py: CGFloat) {
        let canvas = safari.descendants(matching: .any)
            .matching(NSPredicate(format: "label == %@", "브라스윈드 가로 스크롤 슈팅 게임")).firstMatch
        let rect = canvas.exists && canvas.frame.width > 100 ? canvas.frame : safari.webViews.firstMatch.frame
        let scale = min(rect.width / 1280, rect.height / 720)
        let x = rect.midX + (px - 640) * scale
        let y = rect.midY + (py - 360) * scale
        let base = safari.coordinate(withNormalizedOffset: .zero)
        base.withOffset(CGVector(dx: x - safari.frame.minX, dy: y - safari.frame.minY)).press(forDuration: 0.25)
    }

    func testPublicGameInMobileSafari() throws {
        continueAfterFailure = false
        XCUIDevice.shared.orientation = .landscapeLeft
        safari.activate()
        for title in ["Continue", "Not Now", "Start Browsing"] {
            let button = safari.buttons[title]
            if button.exists && button.isHittable { button.tap() }
        }
        // 워크플로가 공개 HTTPS 주소를 먼저 연다. 실행 중에는 Safari의 터치만 사용한다.
        try waitForWords(["haerin", "해린", "출격", "jade"], limit: 85, name: "01-roster")
        tap(590, 650)
        try waitForWords(["coppermagpie", "seomina"], limit: 12, name: "02-mina")
        tap(1104, 649)
        try waitForWords(["한강철도", "한강", "hangang", "hanriver", "구역", "목숨"], limit: 16, name: "03-flight")
        tap(1225, 28)
        try waitForWords(["paused", "resume"], limit: 12, name: "04-paused")
    }
}
