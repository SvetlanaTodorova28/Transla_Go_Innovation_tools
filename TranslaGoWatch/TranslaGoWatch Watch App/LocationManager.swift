import Foundation
import CoreLocation

class LocationManager: NSObject, ObservableObject, CLLocationManagerDelegate {
    private let manager = CLLocationManager()

    @Published var location: CLLocationCoordinate2D?
    @Published var permissionDenied = false

    override init() {
        super.init()
        manager.delegate = self
        manager.desiredAccuracy = kCLLocationAccuracyNearestTenMeters

        print("📍 Requesting location authorization...")
        manager.requestWhenInUseAuthorization()
    }

    func locationManagerDidChangeAuthorization(_ manager: CLLocationManager) {
        switch manager.authorizationStatus {
        case .authorizedWhenInUse, .authorizedAlways:
            print("✅ Location access granted.")
            manager.startUpdatingLocation()
        case .denied, .restricted:
            print("❌ Location access denied.")
            permissionDenied = true
        case .notDetermined:
            print("🔁 Location permission not yet decided.")
        @unknown default:
            print("⚠️ Unknown location authorization status.")
        }
    }

    func locationManager(_ manager: CLLocationManager, didUpdateLocations locations: [CLLocation]) {
        guard let latest = locations.last else { return }
        location = latest.coordinate
        print("📍 Updated location: \(latest.coordinate.latitude), \(latest.coordinate.longitude)")
    }

    func locationManager(_ manager: CLLocationManager, didFailWithError error: Error) {
        print("‼️ Location error: \(error.localizedDescription)")
    }
}
