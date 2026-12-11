package edu.hcmue.edureg;

import org.junit.jupiter.api.DisplayName;
import org.junit.jupiter.params.ParameterizedTest;
import org.junit.jupiter.params.provider.CsvSource;

import static org.junit.jupiter.api.Assertions.assertEquals;

@DisplayName("Bài 9.3 – Xếp loại học lực theo điểm trung bình hệ 4 (BVA)")
class HocLucTest {

    @ParameterizedTest(name = "[{index}] diemTB4 = {0} => {1}")
    @CsvSource({
        "-1.0, Không hợp lệ",
        "-0.1, Không hợp lệ",
        "0.0, Yếu",
        "1.9, Yếu",
        "1.99, Yếu",
        "2.0, Trung bình",
        "2.49, Trung bình",
        "2.5, Khá",
        "3.19, Khá",
        "3.2, Giỏi",
        "3.59, Giỏi",
        "3.6, Xuất sắc",
        "3.99, Xuất sắc",
        "4.0, Xuất sắc",
        "4.1, Không hợp lệ",
        "5.0, Không hợp lệ"
    })
    @DisplayName("Kiểm tra các giá trị biên 0, 2.0, 2.5, 3.2, 3.6, 4.0 và ngoài miền")
    void xepLoaiTaiCacBien(double diemTB4, String mongDoi) {
        // Act
        String thucTe = HocLuc.xepLoaiHocLuc(diemTB4);

        // Assert
        assertEquals(mongDoi, thucTe);
    }
}
