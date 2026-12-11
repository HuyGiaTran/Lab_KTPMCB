package edu.hcmue.edureg;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.api.Test;

import static org.junit.jupiter.api.Assertions.assertEquals;
import static org.junit.jupiter.api.Assertions.assertThrows;

class HocPhiTest {

    @Test
    @DisplayName("P1: soTinChi = 0, ly thuyet, dien N -> ngoai le")
    void p1_invalidCredits_throwsException() {
        assertThrows(IllegalArgumentException.class,
                () -> HocPhi.tinhHocPhi(0, false, 'N'));
    }

    @Test
    @DisplayName("P2: 3 tin chi, ly thuyet, dien N -> 1_500_000")
    void p2_theoryAndGroupN_returnsFull() {
        assertEquals(1_500_000.0, HocPhi.tinhHocPhi(3, false, 'N'), 0.01);
    }

    @Test
    @DisplayName("P3: 3 tin chi, thuc hanh, dien N -> 1_800_000")
    void p3_practiceAndGroupN_returnsWithSurcharge() {
        assertEquals(1_800_000.0, HocPhi.tinhHocPhi(3, true, 'N'), 0.01);
    }

    @Test
    @DisplayName("P4: 3 tin chi, ly thuyet, dien A -> 0")
    void p4_theoryAndGroupA_returnsZero() {
        assertEquals(0.0, HocPhi.tinhHocPhi(3, false, 'A'), 0.01);
    }

    @Test
    @DisplayName("P5: 3 tin chi, ly thuyet, dien B -> 750_000")
    void p5_theoryAndGroupB_returnsHalf() {
        assertEquals(750_000.0, HocPhi.tinhHocPhi(3, false, 'B'), 0.01);
    }
}
