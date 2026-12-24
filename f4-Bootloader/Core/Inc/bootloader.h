
#ifndef INC_BOOTLOADER_H_
#define INC_BOOTLOADER_H_

#include "main.h"
#include "string.h"
#include "stdio.h"

#define BOOTLOADER_HEADER 				0x7F
#define APPLICATION_HEADER 				0x7E
#define BOOTLOADER_VERSION 				0x10

#define GET_HELP 						0x00
#define GET_VERSION 					0x01
#define GET_ID 							0x02
#define READ_MEMORY 					0x11
#define GO_TO_ADDRESS 					0x21
#define WRITE_MEMORY 					0x31
#define ERASE		 					0x43
#define WRITE_PROTECT_UNPROTECT 		0x63
#define READOUT_PROTECT_UNPROTECT 		0x82
#define GET_CHECKSUM 					0xA1
#define RESET_DEVICE					0x89	// kursta adi RESET; HAL'deki RESET (=0) ile karismasin diye RESET_DEVICE

#define ACK 							0x79
#define NACK 							0x1F
#define UNKNOWN							0x99
#define SRAM1_END                    0x2001BFFF
#define SRAM2_END                    0x2001FFFF
#define BKPSRAM_END                  0x40024FFF

// STM32F407: 12 sektor (0-11). Sektor 0 ve 1 bootloader'in (0x08000000 - 0x08007FFF)
#define F407_NUMBER_OF_SECTORS		12
#define APP_FIRST_SECTOR			2
#define ERASE_ALL_APP_SECTORS		0xFF	// N = 0xFF: uygulamanin tum sektorlerini sil (2-11)



void processBootloaderCommand(void);
void handleGetVersion(void);
void handleGetHelp(void);
void handleGetID(void);
void handleReadMemory(void);
void handleGotoAddress(void);
void handleWriteMemory(void);
void handleErase(void);
void handleWriteProtectUnProtect(void);
void handleReadOutProtectUnProtect(void);
void handleResetOperation(void);
uint8_t calculateCRC(char *data, uint16_t startIndex, uint16_t length);
void handleUnKnownCommand(void);
uint8_t verifyAddress(uint32_t address);
HAL_StatusTypeDef flashWrite(uint32_t address, uint8_t *data, uint32_t dataLength);



#endif /* INC_BOOTLOADER_H_ */
