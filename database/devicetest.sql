/*
 Navicat Premium Data Transfer

 Source Server         : localhost
 Source Server Type    : MySQL
 Source Server Version : 80018
 Source Host           : localhost:3306
 Source Schema         : devicetest

 Target Server Type    : MySQL
 Target Server Version : 80018
 File Encoding         : 65001

 Date: 27/03/2023 21:40:47
*/

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

-- ----------------------------
-- Table structure for deviceinfo
-- ----------------------------
DROP TABLE IF EXISTS `deviceinfo`;
CREATE TABLE `deviceinfo`  (
  `DeviceID` int(11) NOT NULL AUTO_INCREMENT COMMENT '主键 编号',
  `DeviceName` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '名称',
  `Manufactor` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '厂家',
  `ProductionPlace` varchar(255) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '产地',
  `ProduceDate` datetime(0) NULL DEFAULT NULL COMMENT '生产日期',
  PRIMARY KEY (`DeviceID`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 66666672 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '二次压降检测仪信息' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of deviceinfo
-- ----------------------------
INSERT INTO `deviceinfo` VALUES (1, 'KS302', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (2, 'zc25', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (3, 'vc1601', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (4, 'vc4700', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (5, 'KS302', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (6, 'vc4700', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (7, 'zc25', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (8, 'ETCR4500', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (9, 'ETCR4500', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (10, 'zc25', NULL, NULL, NULL);
INSERT INTO `deviceinfo` VALUES (11, '123', NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (12, '234', NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (13, '345', NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (14, '456', NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (15, '567', NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (16, '789', NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (17, '8888888', '888888', '2023-03-26', '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (6666666, '66666666', '88888', '2023-03-26', '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (66666667, NULL, NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (66666668, '8888888', '8888888', '88888888888', '2023-03-26 00:00:00');
INSERT INTO `deviceinfo` VALUES (66666669, NULL, NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (66666670, NULL, NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (66666671, NULL, NULL, NULL, '0001-01-01 00:00:00');
INSERT INTO `deviceinfo` VALUES (66666672, NULL, NULL, NULL, '0001-01-01 00:00:00');

-- ----------------------------
-- Table structure for reportinfo
-- ----------------------------
DROP TABLE IF EXISTS `reportinfo`;
CREATE TABLE `reportinfo`  (
  `ReportID` int(11) NOT NULL AUTO_INCREMENT COMMENT '主键    报告编号',
  `DeviceID` int(11) NOT NULL COMMENT '设备编号',
  `DeviceName` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '名称',
  `Manufactor` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '厂家',
  `ProductionPlace` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '产地',
  `TestDate` datetime(0) NULL DEFAULT NULL COMMENT '测试日期',
  `TestID` int(11) NULL DEFAULT NULL COMMENT '测试编号',
  `ProjectType` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '项目类型',
  `GearPosition` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '档位',
  `Percentage` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '百分比',
  `DataMax` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '数据上限',
  `DataMin` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '数据下限',
  `Temprature` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '温度',
  `TestResult` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '测量结果',
  `SecondaryVoltage` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '二次电压',
  `Humidity` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '湿度',
  `Tanφ` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT 'tanφ',
  PRIMARY KEY (`ReportID`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 24 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '报告信息' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of reportinfo
-- ----------------------------
INSERT INTO `reportinfo` VALUES (1, 1, NULL, '惠图电器', '上海', '2022-12-22 22:14:24', 1, 'PT1', '100', '0.2', '0.204', '0.196', '20', '1.5', '100', '80', '1');
INSERT INTO `reportinfo` VALUES (2, 2, NULL, '金川公司', '南京', '2022-12-23 22:15:26', 2, 'PT2', '100', '1', '1.02', '0.98', '33', '1.65', '100', '76', '0.9');
INSERT INTO `reportinfo` VALUES (3, 3, NULL, '惠图电器', '上海', '2022-12-20 22:16:55', 3, 'CT1', '5', '0.05', '0.051', '0.049', '23', '4', '99', '66', '1');
INSERT INTO `reportinfo` VALUES (4, 4, NULL, '胜利仪器', '北京', '2022-12-22 22:18:30', 4, 'CT2', '5', '1', '1.02', '0.98', '33', '4.8', '99', '88', '1');
INSERT INTO `reportinfo` VALUES (5, 5, NULL, '惠图电器', '上海', '2022-12-22 13:18:54', 5, 'PT1', '100', '0.2', '0.204', '0.196', '23', '1.9', '97', '76', '1');
INSERT INTO `reportinfo` VALUES (6, 6, NULL, '胜利仪器', '北京', '2022-12-14 22:19:24', 6, 'PT2', '100', '1', '1.02', '0.98', '28', '5.9', '88', '58', '2');
INSERT INTO `reportinfo` VALUES (7, 7, NULL, '金川公司', '南京', '2022-12-22 22:19:44', 7, 'CT1', '5', '0.05', '0.051', '0.049', '24', '5.6', '97', '55', '1');
INSERT INTO `reportinfo` VALUES (8, 8, NULL, '两仪电器', '广州', '2022-12-21 22:20:11', 8, 'CT2', '5', '1', '1.02', '0.98', '30', '2.7', '55', '55', '1');
INSERT INTO `reportinfo` VALUES (9, 9, NULL, '两仪电器', '广州', '2022-12-22 22:20:41', 9, 'PT1', '100', '0.2', '0.204', '0.196', '33', '2', '66', '83', '1');
INSERT INTO `reportinfo` VALUES (10, 10, NULL, '金川公司', '南京', '2022-12-14 22:21:01', 10, 'PT2', '100', '1', '1.02', '0.98', '33', '2.46', '88', '75', '1');
INSERT INTO `reportinfo` VALUES (11, 1, NULL, '惠图电器', '上海', '2022-12-22 22:21:31', 11, 'PT2', '100', '1', '1.02', '0.98', '77', '3.8', '33', '67', '1');
INSERT INTO `reportinfo` VALUES (12, 1, NULL, '惠图电器', '上海', '2022-12-29 22:21:54', 12, 'CT1', '5', '1', '1.02', '0.98', '33', '4.9', '44', '4.9', '0.9');
INSERT INTO `reportinfo` VALUES (13, 1, NULL, '惠图电器', '上海', '2022-12-14 22:22:16', 13, 'CT2', '5', '1', '1.02', '0.98', '33', '4.99', '45', '99', '1');
INSERT INTO `reportinfo` VALUES (14, 2, NULL, '金川公司', '南京', '2022-12-13 22:22:43', 14, 'CT1', '5', '0.05', '0.051', '0.049', '23', '6.8', '76', '67', '0.9');
INSERT INTO `reportinfo` VALUES (15, 2, NULL, '金川公司', '南京', '2022-12-13 22:23:13', 15, 'PT1', '100', '0.2', '0.204', '0.196', '23', '9', '63', '66', '0.8');
INSERT INTO `reportinfo` VALUES (16, 3, NULL, '惠图电器', '上海', '2022-11-29 22:23:32', 16, 'PT1', '100', '0.2', '0.204', '0.196', '42', '35', '37', '11', '0.8');
INSERT INTO `reportinfo` VALUES (17, 3, NULL, '惠图电器', '上海', '2022-11-29 22:23:53', 17, 'CT2', '5', '1', '1.02', '0.98', '33', '67', '99', '76', '1');
INSERT INTO `reportinfo` VALUES (18, 4, NULL, '胜利仪器', '北京', '2022-12-14 22:24:16', 18, 'PT1', '100', '0.2', '0.204', '0.196', '44', '48', '48', '98', '1');
INSERT INTO `reportinfo` VALUES (19, 4, NULL, '胜利仪器', '北京', '2022-12-07 22:24:29', 19, 'PT2', '100', '1', '1.02', '0.98', '23', '58', '77', '37', '4');
INSERT INTO `reportinfo` VALUES (20, 5, NULL, '惠图电器', '上海', '2022-11-28 22:24:57', 20, 'CT1', '5', '0.05', '0.051', '0.049', '44', '37', '38', '46', '1');
INSERT INTO `reportinfo` VALUES (21, 6, NULL, '胜利仪器', '北京', '2022-11-29 22:25:09', 21, 'CT1', '5', '0.05', '0.051', '0.049', '11', '48', '58', '16', '1');
INSERT INTO `reportinfo` VALUES (22, 15, '567', NULL, NULL, '2023-03-26 21:03:01', 25, 'PT2', '15', '15', '23', '12', '', '', '', '', '');
INSERT INTO `reportinfo` VALUES (23, 9, 'ETCR4500', NULL, NULL, '2023-03-26 21:05:55', 24, 'PT2', '99', '9', '999', '99', '', '', '', '', '');
INSERT INTO `reportinfo` VALUES (24, 15, '567', NULL, NULL, '2023-03-26 21:45:20', 26, 'CT1', '25', '25', '36', '45', '20.0℃', NULL, '100.0V', '80.0%', '1.0000');

-- ----------------------------
-- Table structure for resultinfo
-- ----------------------------
DROP TABLE IF EXISTS `resultinfo`;
CREATE TABLE `resultinfo`  (
  `TestID` int(11) NOT NULL COMMENT '主键，测试编号',
  `DeviceID` int(11) NULL DEFAULT NULL COMMENT '设备编号',
  `TestDate` datetime(0) NULL DEFAULT NULL COMMENT '测试日期',
  `Temprature` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '温度',
  `Humidity` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '湿度',
  `SecondaryVoltage` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '二次电压',
  `TestResult` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '测量结果',
  `Tanφ` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT 'tanφ',
  PRIMARY KEY (`TestID`) USING BTREE
) ENGINE = InnoDB CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '检测结果信息' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of resultinfo
-- ----------------------------
INSERT INTO `resultinfo` VALUES (1, 1, '2022-12-22 22:14:24', '20', '80', '100', '1.5', '1');
INSERT INTO `resultinfo` VALUES (2, 2, '2022-12-23 22:15:26', '33', '76', '100', '1.65', '0.9');
INSERT INTO `resultinfo` VALUES (3, 3, '2022-12-20 22:16:55', '23', '66', '99', '4', '1');
INSERT INTO `resultinfo` VALUES (4, 4, '2022-12-22 22:18:30', '33', '88', '99', '4.8', '1');
INSERT INTO `resultinfo` VALUES (5, 5, '2022-12-22 13:18:54', '23', '76', '97', '1.9', '1');
INSERT INTO `resultinfo` VALUES (6, 6, '2023-03-26 22:15:17', '20.0℃', '80.0%', '100.0V', NULL, '1.0000');
INSERT INTO `resultinfo` VALUES (7, 7, '2022-12-22 22:19:44', '24', '55', '97', '5.6', '1');
INSERT INTO `resultinfo` VALUES (8, 8, '2022-12-21 22:20:11', '30', '55', '55', '2.7', '1');
INSERT INTO `resultinfo` VALUES (9, 9, '2022-12-22 22:20:41', '33', '83', '66', '2', '1');
INSERT INTO `resultinfo` VALUES (10, 10, '2022-12-14 22:21:01', '33', '75', '88', '2.46', '1');
INSERT INTO `resultinfo` VALUES (11, 1, '2022-12-22 22:21:31', '77', '67', '33', '3.8', '1');
INSERT INTO `resultinfo` VALUES (12, 1, '2022-12-29 22:21:54', '33', '4.9', '44', '4.9', '0.9');
INSERT INTO `resultinfo` VALUES (13, 1, '2022-12-14 22:22:16', '33', '99', '45', '4.99', '1');
INSERT INTO `resultinfo` VALUES (14, 2, '2022-12-13 22:22:43', '23', '67', '76', '6.8', '0.9');
INSERT INTO `resultinfo` VALUES (15, 15, '2023-03-26 20:30:13', '20.0℃', '80.0%', '100.0V', NULL, '1.0000');
INSERT INTO `resultinfo` VALUES (16, 3, '2022-11-29 22:23:32', '42', '11', '37', '35', '0.8');
INSERT INTO `resultinfo` VALUES (17, 3, '2022-11-29 22:23:53', '33', '76', '99', '67', '1');
INSERT INTO `resultinfo` VALUES (18, 4, '2022-12-14 22:24:16', '44', '98', '48', '48', '1');
INSERT INTO `resultinfo` VALUES (19, 4, '2022-12-07 22:24:29', '23', '37', '77', '58', '4');
INSERT INTO `resultinfo` VALUES (20, 5, '2022-11-28 22:24:57', '44', '46', '38', '37', '1');
INSERT INTO `resultinfo` VALUES (21, 6, '2022-11-29 22:25:09', '11', '16', '58', '48', '1');
INSERT INTO `resultinfo` VALUES (26, 15, '2023-03-26 20:31:48', '20.0℃', '80.0%', '100.0V', NULL, '1.0000');

-- ----------------------------
-- Table structure for testinfo
-- ----------------------------
DROP TABLE IF EXISTS `testinfo`;
CREATE TABLE `testinfo`  (
  `TestID` int(11) NOT NULL AUTO_INCREMENT COMMENT '主键 测试编号',
  `DeviceID` int(11) NOT NULL COMMENT '设备编号',
  `ProjectType` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '项目类型',
  `GearPosition` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '档位',
  `Percentage` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '百分比',
  `DataMax` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '数据上限',
  `DataMin` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '数据下限',
  `TestState` varchar(50) CHARACTER SET utf8 COLLATE utf8_general_ci NULL DEFAULT NULL COMMENT '检测状态，【测试准备、测试中、测试完成】',
  PRIMARY KEY (`TestID`) USING BTREE
) ENGINE = InnoDB AUTO_INCREMENT = 26 CHARACTER SET = utf8mb4 COLLATE = utf8mb4_0900_ai_ci COMMENT = '实验输入信息' ROW_FORMAT = Dynamic;

-- ----------------------------
-- Records of testinfo
-- ----------------------------
INSERT INTO `testinfo` VALUES (1, 1, 'PT1', '100', '0.2', '0.204', '0.196', '测试准备');
INSERT INTO `testinfo` VALUES (2, 2, 'PT2', '100', '1', '1.02', '0.98', '测试准备');
INSERT INTO `testinfo` VALUES (3, 3, 'CT1', '5', '0.05', '0.051', '0.049', '测试中');
INSERT INTO `testinfo` VALUES (4, 4, 'CT2', '5', '1', '1.02', '0.98', '测试准备');
INSERT INTO `testinfo` VALUES (5, 5, 'PT1', '100', '0.2', '0.204', '0.196', '测试中');
INSERT INTO `testinfo` VALUES (6, 6, 'PT2', '100', '1', '1.02', '0.98', '测试中');
INSERT INTO `testinfo` VALUES (7, 7, 'CT1', '5', '0.05', '0.051', '0.049', '测试准备');
INSERT INTO `testinfo` VALUES (8, 8, 'CT2', '5', '1', '1.02', '0.98', '测试中');
INSERT INTO `testinfo` VALUES (9, 9, 'PT1', '100', '0.2', '0.204', '0.196', '测试准备');
INSERT INTO `testinfo` VALUES (10, 10, 'PT2', '100', '1', '1.02', '0.98', '测试准备');
INSERT INTO `testinfo` VALUES (11, 1, 'PT2', '100', '1', '1.02', '0.98', '测试准备');
INSERT INTO `testinfo` VALUES (12, 1, 'CT1', '5', '1', '1.02', '0.98', '测试准备');
INSERT INTO `testinfo` VALUES (13, 1, 'CT2', '5', '1', '1.02', '0.98', '测试准备');
INSERT INTO `testinfo` VALUES (14, 2, 'CT1', '5', '0.05', '0.051', '0.049', '测试准备');
INSERT INTO `testinfo` VALUES (15, 15, 'PT2', '15', '15', '23', '12', '测试中');
INSERT INTO `testinfo` VALUES (16, 3, 'PT1', '100', '0.2', '0.204', '0.196', '测试完成');
INSERT INTO `testinfo` VALUES (17, 3, 'CT2', '5', '1', '1.02', '0.98', '测试完成');
INSERT INTO `testinfo` VALUES (18, 4, 'PT1', '100', '0.2', '0.204', '0.196', '测试完成');
INSERT INTO `testinfo` VALUES (19, 4, 'PT2', '100', '1', '1.02', '0.98', '测试完成');
INSERT INTO `testinfo` VALUES (20, 5, 'CT1', '5', '0.05', '0.051', '0.049', '测试完成');
INSERT INTO `testinfo` VALUES (21, 6, 'CT1', '5', '0.05', '0.051', '0.049', '测试完成');
INSERT INTO `testinfo` VALUES (22, 6666666, 'PT1', '6666666', '6', '666', '666', '测试中');
INSERT INTO `testinfo` VALUES (23, 8, 'PT1', '6666666', '6', '666', '666', '测试中');
INSERT INTO `testinfo` VALUES (24, 9, 'PT2', '99', '9', '999', '99', '测试完成');
INSERT INTO `testinfo` VALUES (25, 15, 'PT2', '15', '15', '23', '12', '测试完成');
INSERT INTO `testinfo` VALUES (26, 15, 'CT1', '25', '25', '36', '45', '测试完成');

SET FOREIGN_KEY_CHECKS = 1;
